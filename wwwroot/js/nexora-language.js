
(() => {
    "use strict";

    if (window.__nexoraLanguageReady) return;
    window.__nexoraLanguageReady = true;

    const root = document.documentElement;
    const key = "nexora-language";
    const originals = new WeakMap();
    const outputs = new WeakMap();

    const dictionary = {
        "Dashboard": "لوحة التحكم",
        "Management": "الإدارة",
        "Reports": "التقارير",
        "Notifications": "الإشعارات",
        "Finance": "المالية",
        "Payments": "المدفوعات",
        "Maintenance": "الصيانة",
        "Leasing": "التأجير",
        "Retail": "المتاجر",
        "Commercial Units": "الوحدات التجارية",
        "Mall Floors": "أدوار المول",
        "Lease Contracts": "عقود الإيجار",
        "Rent Invoices": "فواتير الإيجار",
        "Maintenance Tickets": "طلبات الصيانة",
        "Store Products": "منتجات المتاجر",
        "Sales Transactions": "عمليات البيع",
        "Users & Technicians": "المستخدمون والفنيون",
        "Search visible records...": "ابحث في السجلات...",
        "Logout": "تسجيل الخروج",
        "Sign Out": "تسجيل الخروج",
        "Sign In": "تسجيل الدخول",
        "Save": "حفظ",
        "Cancel": "إلغاء",
        "Edit": "تعديل",
        "Delete": "حذف",
        "Update": "تحديث",
        "View": "عرض",
        "Print": "طباعة",
        "Actions": "الإجراءات",
        "Status": "الحالة",
        "Date": "التاريخ",
        "Amount": "المبلغ",
        "Category": "الفئة",
        "Priority": "الأولوية",
        "Reference": "المرجع",
        "Open": "مفتوح",
        "Assigned": "تم التعيين",
        "In Progress": "قيد التنفيذ",
        "Resolved": "تم الحل",
        "Pending": "قيد الانتظار",
        "Paid": "مدفوع",
        "Unpaid": "غير مدفوع",
        "Active": "نشط",
        "Inactive": "غير نشط",
        "Expired": "منتهي",
        "Urgent": "عاجل",
        "Warning": "تحذير",
        "Success": "نجاح",
        "Info": "معلومات",
        "Notifications & Alerts": "الإشعارات والتنبيهات",
        "Recent Notifications": "أحدث الإشعارات",
        "Total Notifications": "إجمالي الإشعارات",
        "Unread Notifications": "الإشعارات غير المقروءة",
        "Mark all as read": "تحديد الكل كمقروء",
        "Mark all read": "تحديد الكل كمقروء",
        "View all notifications": "عرض جميع الإشعارات",
        "Current alerts": "التنبيهات الحالية",
        "No notifications available at the moment.": "لا توجد إشعارات حاليًا.",
        "Total Collected": "إجمالي التحصيل",
        "Outstanding": "المبالغ المستحقة",
        "Occupied": "مشغول",
        "Available": "متاح",
        "Reserved": "محجوز",
        "Unit Status Distribution": "توزيع حالات الوحدات",
        "Collections Overview": "نظرة عامة على التحصيلات",
        "Maintenance Workload": "عبء أعمال الصيانة",
        "Store Activity": "نشاط المتاجر",
        "Reports & Insights": "التقارير والمؤشرات",
        "Management Overview": "نظرة عامة للإدارة",
        "Good day,": "يوم سعيد،",
        "Welcome back": "مرحبًا بعودتك"
    };

    function translate(value, language) {
        if (language !== "ar") return value;

        const trimmed = value.trim();
        if (!trimmed) return value;

        const result = dictionary[trimmed];
        if (!result) return value;

        return value.replace(trimmed, result);
    }

    function processText(node, language) {
        const parent = node.parentElement;

        if (!parent || parent.closest(
            "script,style,noscript,textarea,code,pre,[data-no-translate]"
        )) return;

        const current = node.nodeValue || "";
        let original = originals.get(node);
        const last = outputs.get(node);

        if (original === undefined || (last !== undefined && current !== last)) {
            original = current;
            originals.set(node, original);
        }

        const translated = translate(original, language);

        if (translated !== current) {
            node.nodeValue = translated;
        }

        outputs.set(node, translated);
    }

    function translatePage(language) {
        const walker = document.createTreeWalker(
            document.body,
            NodeFilter.SHOW_TEXT
        );

        let node;

        while ((node = walker.nextNode())) {
            processText(node, language);
        }
    }

    function setLanguage(language) {
        language = language === "ar" ? "ar" : "en";

        root.lang = language;
        root.dir = language === "ar" ? "rtl" : "ltr";
        root.dataset.language = language;

        document.body.classList.toggle(
            "is-arabic",
            language === "ar"
        );

        translatePage(language);

        document.querySelectorAll(
            ".nexora-language,[data-language-toggle]"
        ).forEach(button => {
            button.dataset.noTranslate = "true";
            button.textContent = language === "ar" ? "EN" : "عربي";
        });

        try {
            localStorage.setItem(key, language);
        } catch { }

        document.dispatchEvent(
            new CustomEvent("nexora:languageChanged", {
                detail: { language }
            })
        );
    }

    function toggleLanguage() {
        setLanguage(
            (root.dataset.language || "en") === "en" ? "ar" : "en"
        );
    }

    document.addEventListener("click", event => {
        const button = event.target.closest(
            ".nexora-language,[data-language-toggle]"
        );

        if (!button) return;

        event.preventDefault();
        toggleLanguage();
    });

    function init() {
        let language = "en";

        try {
            language = localStorage.getItem(key) || "en";
        } catch { }

        setLanguage(language);

        const observer = new MutationObserver(mutations => {
            const current = root.dataset.language || "en";

            mutations.forEach(mutation => {
                if (mutation.type === "characterData") {
                    processText(mutation.target, current);
                }

                mutation.addedNodes.forEach(node => {
                    if (node.nodeType === Node.TEXT_NODE) {
                        processText(node, current);
                    } else if (node.nodeType === Node.ELEMENT_NODE) {
                        const walker = document.createTreeWalker(
                            node,
                            NodeFilter.SHOW_TEXT
                        );

                        let child;
                        while ((child = walker.nextNode())) {
                            processText(child, current);
                        }
                    }
                });
            });
        });

        observer.observe(document.body, {
            childList: true,
            subtree: true,
            characterData: true
        });
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", init, { once: true });
    } else {
        init();
    }

    window.NexoraLanguage = {
        apply: setLanguage,
        toggle: toggleLanguage,
        current: () => root.dataset.language || "en",
        translate
    };
})();
