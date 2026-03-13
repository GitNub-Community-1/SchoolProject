window.scrollToBottom = (elementId) => {
    var element = document.getElementById(elementId);
    if (element) {
        element.scrollTop = element.scrollHeight;
    }
};

// Простейшая реализация Web Speech API для голоса
window.startVoiceRecognition = (dotNetHelper) => {
    const recognition = new (window.SpeechRecognition || window.webkitSpeechRecognition)();
    recognition.lang = 'ru-RU';
    recognition.onresult = (event) => {
        const text = event.results[0][0].transcript;
            dotNetHelper.invokeMethodAsync('SendMessageFromVoice', text.replace(/отправить/gi, ''));
    };
    recognition.start();
};