window.sipcoreWorkDesk = {
    downloadBase64: function (fileName, contentType, base64) {
        const link = document.createElement("a");
        link.download = fileName;
        link.href = `data:${contentType};base64,${base64}`;
        document.body.appendChild(link);
        link.click();
        link.remove();
    },

    openUrl: function (url) {
        if (!url) {
            return;
        }

        window.open(url, "_blank", "noopener,noreferrer");
    },

    scrollToBottom: function (elementId) {
        requestAnimationFrame(() => {
            const element = document.getElementById(elementId);

            if (element) {
                element.scrollTop = element.scrollHeight;
            }
        });
    }
};
