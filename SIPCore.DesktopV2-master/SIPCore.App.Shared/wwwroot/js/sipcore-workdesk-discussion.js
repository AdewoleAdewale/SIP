window.sipcoreWorkDeskDiscussion = (() => {
    const instances = new Map();

    function getElement(elementId) {
        return document.getElementById(elementId);
    }

    function isNearBottom(element) {
        if (!element) {
            return true;
        }

        const remaining =
            element.scrollHeight -
            element.scrollTop -
            element.clientHeight;

        return remaining <= 90;
    }

    function initialize(elementId, dotNetReference) {
        dispose(elementId);

        const element = getElement(elementId);

        if (!element) {
            return;
        }

        let lastNearBottom = isNearBottom(element);
        let framePending = false;

        const notify = () => {
            framePending = false;

            const currentNearBottom =
                isNearBottom(element);

            if (currentNearBottom === lastNearBottom) {
                return;
            }

            lastNearBottom =
                currentNearBottom;

            dotNetReference
                .invokeMethodAsync(
                    "OnDiscussionScrollChanged",
                    currentNearBottom)
                .catch(() => {});
        };

        const onScroll = () => {
            if (framePending) {
                return;
            }

            framePending = true;
            window.requestAnimationFrame(notify);
        };

        element.addEventListener(
            "scroll",
            onScroll,
            { passive: true });

        instances.set(elementId, {
            element,
            onScroll,
            dotNetReference
        });
    }

    function scrollToLatest(elementId, smooth) {
        const element = getElement(elementId);

        if (!element) {
            return;
        }

        element.scrollTo({
            top: element.scrollHeight,
            behavior: smooth ? "smooth" : "auto"
        });
    }

    function dispose(elementId) {
        const instance =
            instances.get(elementId);

        if (!instance) {
            return;
        }

        instance.element.removeEventListener(
            "scroll",
            instance.onScroll);

        instances.delete(elementId);
    }

    return {
        initialize,
        scrollToLatest,
        dispose
    };
})();