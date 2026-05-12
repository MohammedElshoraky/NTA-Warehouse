window.downloadFileFromUrl = (url, fileName) => {
    const link = document.createElement('a');
    link.href = url;
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
};

window.openInNewTab = function (url) {
    window.open(url, '_blank');
};
