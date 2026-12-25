دليل تشغيل مشروع Mall Management System - Phase 1

1) افتح Visual Studio وافتح الملف Mall_Mangement_System.slnx.
2) تأكد أن SQL Server يعمل.
3) اعمل Restore لملف MallManagementDB.bak المرفق.
4) راجع Connection String داخل appsettings.json. اسم السيرفر الحالي localhost\MSSQLSERVER04؛ غيّر اسم السيرفر فقط إذا كانت نسخة SQL Server عندك باسم مختلف.
5) شغّل المشروع باستخدام HTTPS.

قاعدة البيانات المرفقة:
- ملف MallManagementDB.bak هو النسخة المحدّثة والموسّعة.
- تم التحقق منه باستخدام validation.sql، وإجمالي السجلات 391 سجلًا موزعة على 14 جدولًا.
- بعد Restore شغّل validation.sql للتحقق فقط.
- لا تشغّل create db.sql أو create_tables.sql أو insert_data.sql أو expand_major_tables_to_30.sql على قاعدة البيانات المستعادة.

ملفات SQL:
- create db.sql: إنشاء قاعدة بيانات جديدة.
- create_tables.sql: إنشاء الجداول الأربعة عشر والعلاقات.
- insert_data.sql: إدخال 175 سجلًا أساسيًا عند إنشاء قاعدة جديدة.
- expand_major_tables_to_30.sql: إضافة 214 سجلًا إلى الجداول الرئيسية.
- queries.sql: استعلامات الشاشات والتقارير.
- application_insert_templates.sql: أمثلة INSERT باستخدام Parameters للنماذج المرتبطة بقاعدة البيانات.
- validation.sql: استعلامات قراءة فقط للتحقق من أعداد السجلات.

ملاحظة مهمة حول إعادة إنشاء البيانات:
عند إنشاء قاعدة جديدة وتشغيل create db.sql ثم create_tables.sql ثم insert_data.sql ثم expand_major_tables_to_30.sql بالترتيب، تنتج ملفات SQL عدد 389 سجلًا. أما ملف الـ Backup المرفق فيحتوي على 391 سجلًا؛ إذ توجد به إضافة سجل واحد في USER وسجل واحد في TECHNICIAN غير موجودين ضمن سكربتَي البيانات الأساسي والتوسعة. لذلك تُعد قاعدة البيانات المرفقة هي النسخة المرجعية المعتمدة ذات 391 سجلًا. لا تشغّل سكربت التوسعة عليها مرة أخرى.

الصفحات المرتبطة بقاعدة البيانات:
Dashboard، Floors & Units، Users & Technicians، Leasing، Finance، Operations، Retail، Reports وصفحات Tenant تقرأ البيانات من SQL Server.
صفحة Users & Technicians تحتوي على نماذج إضافة محدودة، وصفحة Tenant Maintenance تحفظ طلب صيانة جديدًا.

حساب Tenant التجريبي:
تستخدم صفحات Tenant المستخدم USER.user_id = 4، وهو مستخدم لديه عقد إيجار موجود في البيانات.
اختيار البوابة في صفحة Sign in للعرض التجريبي فقط ولا ينفذ Authentication حقيقيًا.

نطاق Phase 1:
يشمل المشروع الواجهات، قاعدة البيانات التجريبية، استعلامات SQL وتقرير الشاشات والوظائف.
تسجيل الدخول الحقيقي والصلاحيات الكاملة وعمليات CRUD لكل الوحدات وسير العمل الكامل ضمن Phase 2.

ملاحظة Backend:
يعتمد الكود على Razor Page handlers وADO.NET SQL commands باستخدام Parameters، دون Entity Framework Core أو نظام Migrations.
