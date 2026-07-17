(function () {
    "use strict";

    const bindings = new Map();
    const nearBottomThreshold = 96;

    function getElement(elementId) {
        if (!elementId) {
            return null;
        }

        return document.getElementById(elementId);
    }

    function calculateNearBottom(element) {
        if (!element) {
            return true;
        }

        const remaining =
            element.scrollHeight -
            element.scrollTop -
            element.clientHeight;

        return remaining <= nearBottomThreshold;
    }

    function notify(binding, force) {
        if (!binding || !binding.element || !binding.dotNetReference) {
            return;
        }

        const nearBottom = calculateNearBottom(binding.element);

        if (!force && binding.lastNearBottom === nearBottom) {
            return;
        }

        binding.lastNearBottom = nearBottom;

        binding.dotNetReference
            .invokeMethodAsync(
                "HandleChatScrollStateChanged",
                nearBottom)
            .catch(function () {
                // The Blazor component may already have been disposed.
            });
    }

    function disposeBinding(elementId) {
        const binding = bindings.get(elementId);

        if (!binding) {
            return;
        }

        binding.element.removeEventListener(
            "scroll",
            binding.onScroll);

        if (binding.resizeObserver) {
            binding.resizeObserver.disconnect();
        }

        if (binding.mutationObserver) {
            binding.mutationObserver.disconnect();
        }

        bindings.delete(elementId);
    }

    window.sipcoreMessages = {
        bindScrollContainer: function (elementId, dotNetReference) {
            const element = getElement(elementId);

            if (!element || !dotNetReference) {
                return false;
            }

            const existing = bindings.get(elementId);

            if (existing && existing.element === element) {
                existing.dotNetReference = dotNetReference;
                notify(existing, true);
                return true;
            }

            disposeBinding(elementId);

            const binding = {
                element: element,
                dotNetReference: dotNetReference,
                lastNearBottom: null,
                onScroll: null,
                resizeObserver: null,
                mutationObserver: null
            };

            let scrollFrame = 0;

            binding.onScroll = function () {
                if (scrollFrame) {
                    cancelAnimationFrame(scrollFrame);
                }

                scrollFrame = requestAnimationFrame(function () {
                    scrollFrame = 0;
                    notify(binding, false);
                });
            };

            element.addEventListener(
                "scroll",
                binding.onScroll,
                { passive: true });

            if (typeof ResizeObserver !== "undefined") {
                binding.resizeObserver = new ResizeObserver(function () {
                    notify(binding, false);
                });

                binding.resizeObserver.observe(element);
            }

            if (typeof MutationObserver !== "undefined") {
                binding.mutationObserver = new MutationObserver(function () {
                    notify(binding, false);
                });

                binding.mutationObserver.observe(element, {
                    childList: true,
                    subtree: true,
                    characterData: true
                });
            }

            bindings.set(elementId, binding);
            notify(binding, true);

            return true;
        },

        scrollToLatest: function (elementId, smooth) {
            const element = getElement(elementId);

            if (!element) {
                return false;
            }

            const behavior = smooth ? "smooth" : "auto";

            requestAnimationFrame(function () {
                element.scrollTo({
                    top: element.scrollHeight,
                    left: 0,
                    behavior: behavior
                });

                requestAnimationFrame(function () {
                    const binding = bindings.get(elementId);

                    if (binding) {
                        notify(binding, true);
                    }
                });
            });

            return true;
        },

        isNearBottom: function (elementId) {
            return calculateNearBottom(getElement(elementId));
        },

        disposeScrollContainer: function (elementId) {
            disposeBinding(elementId);
        }
    };
})();
