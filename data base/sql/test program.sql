USE [MallManagementDB];
SELECT '1. USER' AS TableName, COUNT(*) AS TotalRecords, ISNULL(MAX(user_id), 0) AS LastInsertedId FROM [USER]
UNION ALL SELECT '2. MALL_FLOOR', COUNT(*), ISNULL(MAX(floor_id), 0) FROM MALL_FLOOR
UNION ALL SELECT '3. TECHNICIAN', COUNT(*), ISNULL(MAX(technician_id), 0) FROM TECHNICIAN
UNION ALL SELECT '4. COMMERCIAL_UNIT', COUNT(*), ISNULL(MAX(unit_id), 0) FROM COMMERCIAL_UNIT
UNION ALL SELECT '5. LEASE_CONTRACT', COUNT(*), ISNULL(MAX(lease_id), 0) FROM LEASE_CONTRACT
UNION ALL SELECT '6. RENT_INVOICE', COUNT(*), ISNULL(MAX(invoice_id), 0) FROM RENT_INVOICE
UNION ALL SELECT '7. PAYMENT', COUNT(*), ISNULL(MAX(payment_id), 0) FROM PAYMENT
UNION ALL SELECT '8. UTILITY_READING', COUNT(*), ISNULL(MAX(reading_id), 0) FROM UTILITY_READING
UNION ALL SELECT '9. MAINTENANCE_TICKET', COUNT(*), ISNULL(MAX(ticket_id), 0) FROM MAINTENANCE_TICKET
UNION ALL SELECT '10. MAINTENANCE_UPDATE', COUNT(*), ISNULL(MAX(update_id), 0) FROM MAINTENANCE_UPDATE
UNION ALL SELECT '11. STORE_PRODUCT', COUNT(*), ISNULL(MAX(product_id), 0) FROM STORE_PRODUCT
UNION ALL SELECT '12. SALES_TRANSACTION', COUNT(*), ISNULL(MAX(sale_id), 0) FROM SALES_TRANSACTION
UNION ALL SELECT '13. SALES_TRANSACTION_DETAIL', COUNT(*), ISNULL(MAX(sale_detail_id), 0) FROM SALES_TRANSACTION_DETAIL
UNION ALL SELECT '14. PROMOTION', COUNT(*), ISNULL(MAX(promotion_id), 0) FROM PROMOTION;
SELECT 'USER' AS TableName, * FROM [USER] ORDER BY user_id DESC;

SELECT 'MALL_FLOOR' AS TableName, * FROM MALL_FLOOR ORDER BY floor_id DESC;

SELECT 'TECHNICIAN' AS TableName, * FROM TECHNICIAN ORDER BY technician_id DESC;

SELECT 'COMMERCIAL_UNIT' AS TableName, cu.*, mf.floor_name
FROM COMMERCIAL_UNIT cu
LEFT JOIN MALL_FLOOR mf ON cu.floor_id = mf.floor_id
ORDER BY cu.unit_id DESC;

SELECT 'LEASE_CONTRACT' AS TableName, lc.*, u.full_name AS tenant_name, cu.unit_number
FROM LEASE_CONTRACT lc
LEFT JOIN [USER] u ON lc.tenant_user_id = u.user_id
LEFT JOIN COMMERCIAL_UNIT cu ON lc.unit_id = cu.unit_id
ORDER BY lc.lease_id DESC;

SELECT 'RENT_INVOICE' AS TableName, ri.*, cu.unit_number, u.full_name AS tenant_name
FROM RENT_INVOICE ri
LEFT JOIN LEASE_CONTRACT lc ON ri.lease_id = lc.lease_id
LEFT JOIN COMMERCIAL_UNIT cu ON lc.unit_id = cu.unit_id
LEFT JOIN [USER] u ON lc.tenant_user_id = u.user_id
ORDER BY ri.invoice_id DESC;

SELECT 'PAYMENT' AS TableName, p.*, ri.billing_month, ri.status AS invoice_status
FROM PAYMENT p
LEFT JOIN RENT_INVOICE ri ON p.invoice_id = ri.invoice_id
ORDER BY p.payment_id DESC;

SELECT 'UTILITY_READING' AS TableName, * FROM UTILITY_READING ORDER BY reading_id DESC;
SELECT 'MAINTENANCE_TICKET' AS TableName,
       mt.*,
       cu.unit_number,
       u.full_name AS submitted_by_name,
       t.full_name AS technician_name
FROM MAINTENANCE_TICKET mt
LEFT JOIN COMMERCIAL_UNIT cu ON mt.unit_id = cu.unit_id
LEFT JOIN [USER] u ON mt.submitted_by_user_id = u.user_id
LEFT JOIN TECHNICIAN t ON mt.technician_id = t.technician_id
ORDER BY mt.ticket_id DESC;
SELECT 'MAINTENANCE_UPDATE' AS TableName, mu.*, u.full_name AS updated_by_name
FROM MAINTENANCE_UPDATE mu
LEFT JOIN [USER] u ON mu.updated_by_user_id = u.user_id
ORDER BY mu.update_id DESC;
SELECT 'STORE_PRODUCT' AS TableName, sp.*, cu.unit_number
FROM STORE_PRODUCT sp
LEFT JOIN COMMERCIAL_UNIT cu ON sp.unit_id = cu.unit_id
ORDER BY sp.product_id DESC;
SELECT 'SALES_TRANSACTION' AS TableName, st.*, cu.unit_number, u.full_name AS recorded_by_name
FROM SALES_TRANSACTION st
LEFT JOIN COMMERCIAL_UNIT cu ON st.unit_id = cu.unit_id
LEFT JOIN [USER] u ON st.recorded_by_user_id = u.user_id
ORDER BY st.sale_id DESC;
SELECT 'SALES_TRANSACTION_DETAIL' AS TableName, std.*, sp.product_name
FROM SALES_TRANSACTION_DETAIL std
LEFT JOIN STORE_PRODUCT sp ON std.product_id = sp.product_id
ORDER BY std.sale_detail_id DESC;
SELECT 'PROMOTION' AS TableName, pr.*, cu.unit_number, u.full_name AS created_by_name
FROM PROMOTION pr
LEFT JOIN COMMERCIAL_UNIT cu ON pr.unit_id = cu.unit_id
LEFT JOIN [USER] u ON pr.created_by_user_id = u.user_id
ORDER BY pr.promotion_id DESC;