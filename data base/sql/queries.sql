SELECT
    (SELECT COUNT(*) FROM [USER]) AS TotalUsers,
    (SELECT COUNT(*) FROM MALL_FLOOR) AS TotalFloors,
    (SELECT COUNT(*) FROM TECHNICIAN) AS TotalTechnicians,
    (SELECT COUNT(*) FROM COMMERCIAL_UNIT) AS TotalUnits,
    (SELECT COUNT(*) FROM LEASE_CONTRACT) AS TotalLeases,
    (SELECT COUNT(*) FROM RENT_INVOICE) AS TotalInvoices,
    (SELECT COUNT(*) FROM PAYMENT) AS TotalPayments,
    (SELECT COUNT(*) FROM UTILITY_READING) AS TotalUtilityReadings,
    (SELECT COUNT(*) FROM MAINTENANCE_TICKET) AS TotalTickets,
    (SELECT COUNT(*) FROM MAINTENANCE_UPDATE) AS TotalMaintenanceUpdates,
    (SELECT COUNT(*) FROM STORE_PRODUCT) AS TotalProducts,
    (SELECT COUNT(*) FROM SALES_TRANSACTION) AS TotalSales,
    (SELECT COUNT(*) FROM SALES_TRANSACTION_DETAIL) AS TotalSaleDetails,
    (SELECT COUNT(*) FROM PROMOTION) AS TotalPromotions;
SELECT floor_id, floor_name, floor_number, zone
FROM MALL_FLOOR
ORDER BY floor_number;
SELECT COMMERCIAL_UNIT.unit_id, COMMERCIAL_UNIT.unit_number,
       COMMERCIAL_UNIT.unit_type, COMMERCIAL_UNIT.area_sqm,
       COMMERCIAL_UNIT.base_rent, COMMERCIAL_UNIT.status,
       MALL_FLOOR.floor_name
FROM COMMERCIAL_UNIT
JOIN MALL_FLOOR ON COMMERCIAL_UNIT.floor_id = MALL_FLOOR.floor_id
ORDER BY COMMERCIAL_UNIT.unit_id;
SELECT user_id, full_name, email, role, phone, status
FROM [USER]
ORDER BY user_id;
SELECT technician_id, full_name, phone, specialization, status
FROM TECHNICIAN
ORDER BY technician_id;
SELECT LEASE_CONTRACT.lease_id, [USER].full_name AS TenantName,
       COMMERCIAL_UNIT.unit_number, LEASE_CONTRACT.start_date,
       LEASE_CONTRACT.end_date, LEASE_CONTRACT.monthly_rent,
       LEASE_CONTRACT.deposit_amount, LEASE_CONTRACT.status
FROM LEASE_CONTRACT
JOIN [USER] ON LEASE_CONTRACT.tenant_user_id = [USER].user_id
JOIN COMMERCIAL_UNIT ON LEASE_CONTRACT.unit_id = COMMERCIAL_UNIT.unit_id
ORDER BY LEASE_CONTRACT.lease_id;
SELECT RENT_INVOICE.invoice_id, [USER].full_name AS TenantName,
       COMMERCIAL_UNIT.unit_number, RENT_INVOICE.billing_month,
       RENT_INVOICE.rent_amount, RENT_INVOICE.utility_amount,
       RENT_INVOICE.total_amount, RENT_INVOICE.due_date,
       RENT_INVOICE.status
FROM RENT_INVOICE
JOIN LEASE_CONTRACT ON RENT_INVOICE.lease_id = LEASE_CONTRACT.lease_id
JOIN [USER] ON LEASE_CONTRACT.tenant_user_id = [USER].user_id
JOIN COMMERCIAL_UNIT ON LEASE_CONTRACT.unit_id = COMMERCIAL_UNIT.unit_id
ORDER BY RENT_INVOICE.invoice_id;
SELECT PAYMENT.payment_id, RENT_INVOICE.invoice_id,
       [USER].full_name AS TenantName, PAYMENT.payment_date,
       PAYMENT.amount, PAYMENT.payment_method, PAYMENT.transaction_reference,
       PAYMENT.payment_status
FROM PAYMENT
JOIN RENT_INVOICE ON PAYMENT.invoice_id = RENT_INVOICE.invoice_id
JOIN LEASE_CONTRACT ON RENT_INVOICE.lease_id = LEASE_CONTRACT.lease_id
JOIN [USER] ON LEASE_CONTRACT.tenant_user_id = [USER].user_id
ORDER BY PAYMENT.payment_id;
SELECT UTILITY_READING.reading_id, RENT_INVOICE.invoice_id,
       COMMERCIAL_UNIT.unit_number, UTILITY_READING.utility_type,
       UTILITY_READING.previous_reading, UTILITY_READING.current_reading,
       UTILITY_READING.consumption, UTILITY_READING.reading_date
FROM UTILITY_READING
JOIN RENT_INVOICE ON UTILITY_READING.invoice_id = RENT_INVOICE.invoice_id
JOIN LEASE_CONTRACT ON RENT_INVOICE.lease_id = LEASE_CONTRACT.lease_id
JOIN COMMERCIAL_UNIT ON LEASE_CONTRACT.unit_id = COMMERCIAL_UNIT.unit_id
ORDER BY UTILITY_READING.reading_id;
SELECT MAINTENANCE_TICKET.ticket_id, COMMERCIAL_UNIT.unit_number,
       [USER].full_name AS SubmittedBy, TECHNICIAN.full_name AS TechnicianName,
       MAINTENANCE_TICKET.title, MAINTENANCE_TICKET.description,
       MAINTENANCE_TICKET.priority, MAINTENANCE_TICKET.status,
       MAINTENANCE_TICKET.created_at
FROM MAINTENANCE_TICKET
JOIN COMMERCIAL_UNIT ON MAINTENANCE_TICKET.unit_id = COMMERCIAL_UNIT.unit_id
JOIN [USER] ON MAINTENANCE_TICKET.submitted_by_user_id = [USER].user_id
LEFT JOIN TECHNICIAN ON MAINTENANCE_TICKET.technician_id = TECHNICIAN.technician_id
ORDER BY MAINTENANCE_TICKET.ticket_id;

SELECT MAINTENANCE_UPDATE.update_id, MAINTENANCE_TICKET.ticket_id,
       [USER].full_name AS UpdatedBy, MAINTENANCE_UPDATE.status,
       MAINTENANCE_UPDATE.update_note, MAINTENANCE_UPDATE.updated_at
FROM MAINTENANCE_UPDATE
JOIN MAINTENANCE_TICKET ON MAINTENANCE_UPDATE.ticket_id = MAINTENANCE_TICKET.ticket_id
JOIN [USER] ON MAINTENANCE_UPDATE.updated_by_user_id = [USER].user_id
ORDER BY MAINTENANCE_UPDATE.update_id;
SELECT STORE_PRODUCT.product_id, COMMERCIAL_UNIT.unit_number,
       STORE_PRODUCT.product_name, STORE_PRODUCT.sku,
       STORE_PRODUCT.category, STORE_PRODUCT.unit_price,
       STORE_PRODUCT.stock_quantity, STORE_PRODUCT.reorder_level
FROM STORE_PRODUCT
JOIN COMMERCIAL_UNIT ON STORE_PRODUCT.unit_id = COMMERCIAL_UNIT.unit_id
ORDER BY STORE_PRODUCT.product_id;
SELECT SALES_TRANSACTION.sale_id, COMMERCIAL_UNIT.unit_number,
       [USER].full_name AS RecordedBy, SALES_TRANSACTION.sale_date,
       SALES_TRANSACTION.payment_method, SALES_TRANSACTION.total_amount
FROM SALES_TRANSACTION
JOIN COMMERCIAL_UNIT ON SALES_TRANSACTION.unit_id = COMMERCIAL_UNIT.unit_id
JOIN [USER] ON SALES_TRANSACTION.recorded_by_user_id = [USER].user_id
ORDER BY SALES_TRANSACTION.sale_id;
SELECT SALES_TRANSACTION_DETAIL.sale_detail_id, SALES_TRANSACTION.sale_id,
       STORE_PRODUCT.product_name, SALES_TRANSACTION_DETAIL.quantity,
       SALES_TRANSACTION_DETAIL.unit_price_at_sale,
       SALES_TRANSACTION_DETAIL.line_total
FROM SALES_TRANSACTION_DETAIL
JOIN SALES_TRANSACTION ON SALES_TRANSACTION_DETAIL.sale_id = SALES_TRANSACTION.sale_id
JOIN STORE_PRODUCT ON SALES_TRANSACTION_DETAIL.product_id = STORE_PRODUCT.product_id
ORDER BY SALES_TRANSACTION_DETAIL.sale_detail_id;
SELECT PROMOTION.promotion_id, COMMERCIAL_UNIT.unit_number,
       [USER].full_name AS CreatedBy, PROMOTION.title,
       PROMOTION.discount_type, PROMOTION.discount_value,
       PROMOTION.start_date, PROMOTION.end_date, PROMOTION.status
FROM PROMOTION
JOIN COMMERCIAL_UNIT ON PROMOTION.unit_id = COMMERCIAL_UNIT.unit_id
JOIN [USER] ON PROMOTION.created_by_user_id = [USER].user_id
ORDER BY PROMOTION.promotion_id;
SELECT LEASE_CONTRACT.lease_id, COMMERCIAL_UNIT.unit_number,
       LEASE_CONTRACT.start_date, LEASE_CONTRACT.end_date,
       LEASE_CONTRACT.monthly_rent, LEASE_CONTRACT.deposit_amount,
       LEASE_CONTRACT.status
FROM LEASE_CONTRACT
JOIN COMMERCIAL_UNIT ON LEASE_CONTRACT.unit_id = COMMERCIAL_UNIT.unit_id
WHERE LEASE_CONTRACT.tenant_user_id = 4;
SELECT RENT_INVOICE.invoice_id, RENT_INVOICE.billing_month,
       COMMERCIAL_UNIT.unit_number, RENT_INVOICE.total_amount,
       RENT_INVOICE.due_date, RENT_INVOICE.status
FROM RENT_INVOICE
JOIN LEASE_CONTRACT ON RENT_INVOICE.lease_id = LEASE_CONTRACT.lease_id
JOIN COMMERCIAL_UNIT ON LEASE_CONTRACT.unit_id = COMMERCIAL_UNIT.unit_id
WHERE LEASE_CONTRACT.tenant_user_id = 4
ORDER BY RENT_INVOICE.billing_month DESC;
SELECT PAYMENT.payment_id, PAYMENT.invoice_id, PAYMENT.payment_date,
       PAYMENT.amount, PAYMENT.payment_method, PAYMENT.payment_status
FROM PAYMENT
JOIN RENT_INVOICE ON PAYMENT.invoice_id = RENT_INVOICE.invoice_id
JOIN LEASE_CONTRACT ON RENT_INVOICE.lease_id = LEASE_CONTRACT.lease_id
WHERE LEASE_CONTRACT.tenant_user_id = 4
ORDER BY PAYMENT.payment_id DESC;
SELECT MAINTENANCE_TICKET.ticket_id, COMMERCIAL_UNIT.unit_number,
       MAINTENANCE_TICKET.title, MAINTENANCE_TICKET.priority,
       MAINTENANCE_TICKET.status, TECHNICIAN.full_name AS TechnicianName,
       MAINTENANCE_TICKET.created_at
FROM MAINTENANCE_TICKET
JOIN COMMERCIAL_UNIT ON MAINTENANCE_TICKET.unit_id = COMMERCIAL_UNIT.unit_id
LEFT JOIN TECHNICIAN ON MAINTENANCE_TICKET.technician_id = TECHNICIAN.technician_id
WHERE MAINTENANCE_TICKET.submitted_by_user_id = 4
ORDER BY MAINTENANCE_TICKET.ticket_id DESC;
SELECT STORE_PRODUCT.product_id, STORE_PRODUCT.product_name,
       STORE_PRODUCT.sku, STORE_PRODUCT.category,
       STORE_PRODUCT.unit_price, STORE_PRODUCT.stock_quantity,
       STORE_PRODUCT.reorder_level
FROM STORE_PRODUCT
WHERE STORE_PRODUCT.unit_id =
    (SELECT unit_id FROM LEASE_CONTRACT
     WHERE lease_id = (SELECT MIN(lease_id) FROM LEASE_CONTRACT WHERE tenant_user_id = 4))
ORDER BY STORE_PRODUCT.product_id;
SELECT SALES_TRANSACTION.sale_id, SALES_TRANSACTION.sale_date,
       SALES_TRANSACTION.payment_method, SALES_TRANSACTION.total_amount
FROM SALES_TRANSACTION
WHERE SALES_TRANSACTION.unit_id =
    (SELECT unit_id FROM LEASE_CONTRACT
     WHERE lease_id = (SELECT MIN(lease_id) FROM LEASE_CONTRACT WHERE tenant_user_id = 4))
ORDER BY SALES_TRANSACTION.sale_id DESC;
SELECT PROMOTION.promotion_id, PROMOTION.title,
       PROMOTION.discount_type, PROMOTION.discount_value,
       PROMOTION.start_date, PROMOTION.end_date, PROMOTION.status
FROM PROMOTION
WHERE PROMOTION.unit_id =
    (SELECT unit_id FROM LEASE_CONTRACT
     WHERE lease_id = (SELECT MIN(lease_id) FROM LEASE_CONTRACT WHERE tenant_user_id = 4))
ORDER BY PROMOTION.promotion_id;
SELECT status, COUNT(*) AS TotalUnits
FROM COMMERCIAL_UNIT
GROUP BY status;
SELECT status, COUNT(*) AS TotalInvoices, SUM(total_amount) AS TotalAmount
FROM RENT_INVOICE
GROUP BY status;
SELECT status, COUNT(*) AS TotalTickets
FROM MAINTENANCE_TICKET
GROUP BY status;
SELECT payment_method, COUNT(*) AS PaymentCount, SUM(amount) AS TotalPaid
FROM PAYMENT
GROUP BY payment_method;
SELECT category, COUNT(*) AS ProductCount, SUM(stock_quantity) AS TotalStock
FROM STORE_PRODUCT
GROUP BY category;
SELECT unit_id, COUNT(*) AS ProductCount
FROM STORE_PRODUCT
GROUP BY unit_id;
SELECT sale_date, COUNT(*) AS SalesCount, SUM(total_amount) AS TotalSales
FROM SALES_TRANSACTION
GROUP BY sale_date
ORDER BY sale_date;
SELECT product_id, product_name, unit_number, stock_quantity, reorder_level
FROM STORE_PRODUCT
JOIN COMMERCIAL_UNIT ON STORE_PRODUCT.unit_id = COMMERCIAL_UNIT.unit_id
WHERE stock_quantity <= reorder_level
ORDER BY stock_quantity;