window.sipcoreAiReports = {
    downloadBase64: function (fileName, contentType, base64) {
        const link = document.createElement("a");
        link.download = fileName || "SIPCore-AI-Report.pdf";
        link.href = `data:${contentType || "application/pdf"};base64,${base64}`;
        document.body.appendChild(link);
        link.click();
        link.remove();
    }
};
