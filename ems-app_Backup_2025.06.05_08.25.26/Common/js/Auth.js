function fadeOutResultLabel() {
    var resultLabel = document.getElementById('lblResult');
    if (resultLabel) {
        setTimeout(function () {
            resultLabel.style.transition = 'opacity 1s';
            resultLabel.style.opacity = '0';
            setTimeout(function () {
                resultLabel.style.display = 'none';
            }, 1000);
        }, 3000);
    } else {
        console.log('Result label not found');
    }
}
function showAndFadeOutResultLabel() {
    var resultLabel = document.getElementById('lblResult');
    if (resultLabel) {
        resultLabel.style.display = 'block';
        resultLabel.style.opacity = '1';
        fadeOutResultLabel();
    } else {
        console.log('Result label not found');
    }
}