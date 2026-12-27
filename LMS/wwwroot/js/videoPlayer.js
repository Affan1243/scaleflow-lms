window.lmsVideoPlayer = {
    init: function (videoElement, dotNetHelper) {
        if (!videoElement) return;

        // Throttle updates to every 5 seconds to prevent database spam
        let lastUpdateTime = 0;

        videoElement.ontimeupdate = function () {
            let currentTime = Math.floor(videoElement.currentTime);

            if (currentTime - lastUpdateTime >= 5) {
                lastUpdateTime = currentTime;
                dotNetHelper.invokeMethodAsync('UpdateWatchTime', currentTime);
            }
        };

        videoElement.onended = function () {
            dotNetHelper.invokeMethodAsync('VideoEnded');
        };
    }
};