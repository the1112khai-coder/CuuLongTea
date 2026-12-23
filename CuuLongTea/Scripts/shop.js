(() => {
    "use strict";
    const $ = selector => document.querySelector(selector);
    const add = $("#add");
    if (add) {
        const input = $("#quantity");
        const money = new Intl.NumberFormat("vi-VN");
        function calculate() {
            const price = Number(add.dataset.price) + (add.elements.size.value === "L" ? 6000 : 0) + (add.elements.topping.value ? 5000 : 0);
            $("#amount").value = input.validity.valid ? money.format(input.valueAsNumber * price) + " đ" : "Chọn 1–99 ly";
            add.querySelector("[data-step='-1']").disabled = input.valueAsNumber <= 1;
            add.querySelector("[data-step='1']").disabled = input.valueAsNumber >= 99;
        }
        input.addEventListener("beforeinput", event => {
            if (event.data && /[^0-9]/.test(event.data)) event.preventDefault();
        });
        add.addEventListener("input", calculate);
        add.querySelectorAll("[data-step]").forEach(button => button.addEventListener("click", () => {
            input.value = Math.max(1, Math.min(99, (Number(input.value) || 0) + Number(button.dataset.step)));
            calculate();
        }));
        window.addEventListener("pageshow", calculate);
        calculate();
    }

    if ($("#payment")) {
        $("#payment").addEventListener("submit", () => {
            $("#payment button").disabled = true;
            $("#payment button").textContent = "Đang lưu đơn…";
        });
        window.addEventListener("pageshow", e => { if (e.persisted) location.reload(); });
    }

    const drawer = $("#drawer");
    const panel = $("#panel");
    const cart = $("#cart-page");
    const opener = $(".open-bag");
    if (!drawer || !drawer.showModal || !window.fetch || !window.SubmitEvent ||
        !("submitter" in SubmitEvent.prototype)) return;

    let busy = false;
    let origin;
    $("#close").addEventListener("click", () => drawer.close());
    drawer.addEventListener("click", event => {
        if (event.target === drawer && event.clientX < drawer.getBoundingClientRect().left) drawer.close();
    });
    drawer.addEventListener("close", () => {
        if (origin && origin.isConnected) origin.focus({ preventScroll: true });
    });
    // Cả trang giỏ và ngăn trượt đều dùng cùng kết quả do máy chủ tính.
    async function update(trigger, form) {
        if (busy) return;
        busy = true;
        const opening = !form || form === add;
        const scope = drawer.open ? panel : cart;
        const position = scope ? Array.from(scope.querySelectorAll(".cart-row button")).indexOf(trigger) : -1;
        const options = { headers: { "X-Requested-With": "XMLHttpRequest" }, cache: "no-store" };
        if (form) {
            options.method = "POST";
            options.body = new FormData(form);
            if (trigger && trigger.name) options.body.append(trigger.name, trigger.value);
        }
        const pending = form || opener;
        pending.setAttribute("aria-busy", "true");
        $("#notice").textContent = "";
        try {
            const response = await fetch(form ? form.action : opener.dataset.panel, options);
            if (!response.ok || response.redirected) throw new Error("Cart");
            const template = document.createElement("template");
            template.innerHTML = (await response.text()).trim();
            const body = template.content.querySelector(".bag-body");
            if (!body) throw new Error("Cart");
            $("#count").textContent = body.dataset.count;
            if (cart) cart.replaceChildren(body.cloneNode(true));
            panel.replaceChildren(body);
            if (form === add && !body.querySelector(".warning")) {
                const message = document.createElement("p");
                message.setAttribute("role", "status");
                message.className = "added";
                message.textContent = "Đã thêm " + $("#quantity").value + " ly " + $("h1").textContent + " vào giỏ.";
                panel.prepend(message);
            }
            if (opening) {
                origin = trigger;
                drawer.classList.toggle("keyboard", trigger.matches(":focus-visible"));
                drawer.showModal();
                drawer.scrollTop = 0;
                $("#close").focus();
            } else if (position >= 0 && (scope === cart || drawer.open)) {
                const next = scope.querySelectorAll(".cart-row button")[position];
                (next && !next.disabled ? next : scope.querySelector("button:not(:disabled),a.btn"))?.focus({ preventScroll: true });
            }
        } catch {
            if (!form) { window.location.assign(opener.href); return; }
            const status = drawer.open ? document.createElement("p") : $("#notice");
            status.textContent = "Chưa nhận được kết quả. Bạn mở lại trang giỏ hàng để kiểm tra nhé.";
            if (drawer.open) {
                status.setAttribute("role", "alert");
                panel.prepend(status);
                drawer.scrollTop = 0;
            }
        } finally {
            pending.removeAttribute("aria-busy");
            busy = false;
        }
    }
    opener.addEventListener("click", event => {
        if (event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;
        event.preventDefault();
        update(opener);
    });
    document.addEventListener("submit", event => {
        if (!event.target.matches(".cart-action")) return;
        event.preventDefault();
        update(event.submitter || document.activeElement, event.target);
    });
    window.addEventListener("pageshow", event => {
        if (event.persisted) location.reload();
    });
})();
