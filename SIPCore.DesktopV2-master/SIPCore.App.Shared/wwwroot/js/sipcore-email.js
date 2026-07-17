window.sipcoreEmail = {
    downloadBase64: function (fileName, contentType, base64) {
        const link = document.createElement("a");
        link.download = fileName || "attachment";
        link.href = `data:${contentType || "application/octet-stream"};base64,${base64}`;
        document.body.appendChild(link);
        link.click();
        link.remove();
    }
};
