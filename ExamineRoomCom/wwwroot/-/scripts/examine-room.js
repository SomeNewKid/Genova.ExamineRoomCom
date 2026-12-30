/* Website scripts */
(function () {
    "use strict";

    document.querySelectorAll("details.spoilers > ul > li").forEach((item, index) => {
        const content = Array.from(item.childNodes);
        const button = document.createElement("button");
        button.type = "button";
        button.className = "reveal-spoiler";
        button.textContent = "Click to reveal";
        button.setAttribute("aria-label", "Click to reveal spoiler " + (index + 1));

        button.addEventListener("click", () => {
            item.replaceChildren(...content);

            // Keep focus at the revealed tip without adding a permanent tab stop.
            item.tabIndex = -1;
            item.addEventListener("blur", () => item.removeAttribute("tabindex"), { once: true });
            item.focus({ preventScroll: true });
        }, { once: true });

        item.replaceChildren(button);
    });
})();
