window.sipcoreMedia = (() => {
    let mediaStream = null;
    let audioContext = null;
    let sourceNode = null;
    let processorNode = null;
    let silentGainNode = null;
    let recordedChunks = [];
    let recordedSampleCount = 0;
    let inputSampleRate = 48000;
    let recordingStartedAt = 0;
    let recording = false;

    async function startRecording() {
        if (recording) {
            return true;
        }

        if (!navigator.mediaDevices ||
            !navigator.mediaDevices.getUserMedia) {
            throw new Error(
                "Audio recording is not supported on this device.");
        }

        mediaStream =
            await navigator.mediaDevices.getUserMedia({
                audio: {
                    channelCount: 1,
                    echoCancellation: true,
                    noiseSuppression: true,
                    autoGainControl: true
                }
            });

        const AudioContextType =
            window.AudioContext ||
            window.webkitAudioContext;

        if (!AudioContextType) {
            stopTracks();

            throw new Error(
                "The Web Audio API is not supported on this device.");
        }

        audioContext =
            new AudioContextType();

        if (audioContext.state === "suspended") {
            await audioContext.resume();
        }

        inputSampleRate =
            audioContext.sampleRate || 48000;

        recordedChunks = [];
        recordedSampleCount = 0;

        sourceNode =
            audioContext.createMediaStreamSource(
                mediaStream);

        /*
         * ScriptProcessorNode is intentionally used because it remains
         * available in WebView2 and Safari/WebKit. It gives us raw PCM,
         * which we encode as a standards-compliant 16-bit mono WAV.
         */
        processorNode =
            audioContext.createScriptProcessor(
                4096,
                1,
                1);

        silentGainNode =
            audioContext.createGain();

        silentGainNode.gain.value =
            0;

        processorNode.onaudioprocess =
            event => {
                if (!recording) {
                    return;
                }

                const input =
                    event.inputBuffer.getChannelData(0);

                const copy =
                    new Float32Array(input.length);

                copy.set(input);

                recordedChunks.push(copy);
                recordedSampleCount += copy.length;
            };

        sourceNode.connect(
            processorNode);

        processorNode.connect(
            silentGainNode);

        silentGainNode.connect(
            audioContext.destination);

        recordingStartedAt =
            Date.now();

        recording =
            true;

        return true;
    }

    async function stopRecording() {
        if (!recording) {
            return null;
        }

        recording =
            false;

        const durationSeconds =
            recordingStartedAt > 0
                ? Math.max(
                    0,
                    (Date.now() - recordingStartedAt) / 1000)
                : 0;

        const pcm =
            mergeFloat32Arrays(
                recordedChunks,
                recordedSampleCount);

        cleanupGraph();
        stopTracks();

        if (!pcm ||
            pcm.length === 0) {
            await closeAudioContext();

            resetState();

            throw new Error(
                "The recorded voice note is empty.");
        }

        const wavBuffer =
            encodeMonoPcm16Wav(
                pcm,
                inputSampleRate);

        const bytes =
            new Uint8Array(
                wavBuffer);

        const base64 =
            bytesToBase64(
                bytes);

        const fileName =
            `voice-${Date.now()}.wav`;

        await closeAudioContext();

        resetState();

        return {
            base64,
            mimeType: "audio/wav",
            size: bytes.length,
            fileName,
            durationSeconds
        };
    }

    async function cancelRecording() {
        recording =
            false;

        cleanupGraph();
        stopTracks();

        await closeAudioContext();

        resetState();
    }

    function cleanupGraph() {
        if (processorNode) {
            try {
                processorNode.onaudioprocess =
                    null;

                processorNode.disconnect();
            } catch {
            }
        }

        if (sourceNode) {
            try {
                sourceNode.disconnect();
            } catch {
            }
        }

        if (silentGainNode) {
            try {
                silentGainNode.disconnect();
            } catch {
            }
        }

        processorNode = null;
        sourceNode = null;
        silentGainNode = null;
    }

    function stopTracks() {
        if (mediaStream) {
            mediaStream
                .getTracks()
                .forEach(track => {
                    try {
                        track.stop();
                    } catch {
                    }
                });
        }

        mediaStream = null;
    }

    async function closeAudioContext() {
        if (!audioContext) {
            return;
        }

        try {
            if (audioContext.state !== "closed") {
                await audioContext.close();
            }
        } catch {
        }

        audioContext = null;
    }

    function resetState() {
        recordedChunks = [];
        recordedSampleCount = 0;
        recordingStartedAt = 0;
        recording = false;
    }

    function mergeFloat32Arrays(
        chunks,
        totalLength) {
        const result =
            new Float32Array(
                totalLength);

        let offset = 0;

        for (const chunk of chunks) {
            result.set(
                chunk,
                offset);

            offset +=
                chunk.length;
        }

        return result;
    }

    function encodeMonoPcm16Wav(
        samples,
        sampleRate) {
        const bytesPerSample = 2;
        const channelCount = 1;
        const dataLength =
            samples.length *
            bytesPerSample;

        const buffer =
            new ArrayBuffer(
                44 + dataLength);

        const view =
            new DataView(
                buffer);

        writeAscii(
            view,
            0,
            "RIFF");

        view.setUint32(
            4,
            36 + dataLength,
            true);

        writeAscii(
            view,
            8,
            "WAVE");

        writeAscii(
            view,
            12,
            "fmt ");

        view.setUint32(
            16,
            16,
            true);

        view.setUint16(
            20,
            1,
            true);

        view.setUint16(
            22,
            channelCount,
            true);

        view.setUint32(
            24,
            sampleRate,
            true);

        view.setUint32(
            28,
            sampleRate *
            channelCount *
            bytesPerSample,
            true);

        view.setUint16(
            32,
            channelCount *
            bytesPerSample,
            true);

        view.setUint16(
            34,
            16,
            true);

        writeAscii(
            view,
            36,
            "data");

        view.setUint32(
            40,
            dataLength,
            true);

        let offset = 44;

        for (let index = 0;
            index < samples.length;
            index++) {
            const sample =
                Math.max(
                    -1,
                    Math.min(
                        1,
                        samples[index]));

            const pcmValue =
                sample < 0
                    ? sample * 0x8000
                    : sample * 0x7fff;

            view.setInt16(
                offset,
                pcmValue,
                true);

            offset +=
                bytesPerSample;
        }

        return buffer;
    }

    function writeAscii(
        view,
        offset,
        value) {
        for (let index = 0;
            index < value.length;
            index++) {
            view.setUint8(
                offset + index,
                value.charCodeAt(index));
        }
    }

    function bytesToBase64(
        bytes) {
        let binary =
            "";

        const chunkSize =
            0x8000;

        for (let index = 0;
            index < bytes.length;
            index += chunkSize) {
            binary +=
                String.fromCharCode.apply(
                    null,
                    bytes.subarray(
                        index,
                        Math.min(
                            index + chunkSize,
                            bytes.length)));
        }

        return btoa(
            binary);
    }

    function openUrl(
        url) {
        if (!url) {
            return;
        }

        window.open(
            url,
            "_blank",
            "noopener,noreferrer");
    }

    return {
        startRecording,
        stopRecording,
        cancelRecording,
        openUrl
    };
})();