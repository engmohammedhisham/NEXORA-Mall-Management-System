USE [MallManagementDB];
INSERT INTO [USER] (user_id, full_name, email, password_hash, role, phone, status)
VALUES
(1, 'Mohammed Hisham Samir', 'mohammed.hisham@meridianmall.com', '12345', 'Mall Administrator', '01024567831', 'Active'),
(2, 'Saifallah Mahmoud Gad', 'saifallah.gad@meridianmall.com', '12345', 'Mall Administrator', '01132457896', 'Active'),
(3, 'Bassel Mohammed Ezzat', 'bassel.ezzat@meridianmall.com', '12345', 'Mall Administrator', '01276413985', 'Active'),
(4, 'Omar Hassan Ali', 'omar.hassan@meridianmall.com', '12345', 'Store Manager/Tenant', '01098765432', 'Active'),
(5, 'Youssef Ahmed Mostafa', 'youssef.ahmed@meridianmall.com', '12345', 'Store Manager/Tenant', '01123456789', 'Active'),
(6, 'Nourhan Tarek Mahmoud', 'nourhan.tarek@meridianmall.com', '12345', 'Store Manager/Tenant', '01234567891', 'Active'),
(7, 'Mariam Khaled Ibrahim', 'mariam.khaled@meridianmall.com', '12345', 'Store Manager/Tenant', '01556781234', 'Active'),
(8, 'Karim Wael Fathy', 'karim.wael@meridianmall.com', '12345', 'Store Manager/Tenant', '01067894523', 'Active'),
(9, 'Salma Hany Abdelrahman', 'salma.hany@meridianmall.com', '12345', 'Store Manager/Tenant', '01187654320', 'Active'),
(10, 'Mahmoud Sherif Adel', 'mahmoud.sherif@meridianmall.com', '12345', 'Store Manager/Tenant', '01298765430', 'Active');
INSERT INTO MALL_FLOOR (floor_id, floor_name, floor_number, zone)
VALUES
(1, 'Basement', -1, 'Parking and Services'),
(2, 'Ground Floor', 0, 'Main Entrance and Retail'),
(3, 'First Floor', 1, 'Fashion and Lifestyle'),
(4, 'Second Floor', 2, 'Food and Entertainment'),
(5, 'Third Floor', 3, 'Clinics and Offices');
INSERT INTO TECHNICIAN (technician_id, full_name, phone, specialization, status)
VALUES
(1, 'Hany Mahmoud Ibrahim', '01055671234', 'Electrical Maintenance', 'Active'),
(2, 'Mostafa Adel Hassan', '01122345678', 'Air Conditioning', 'Active'),
(3, 'Tarek Samir Fawzy', '01223456789', 'Plumbing', 'Active'),
(4, 'Ahmed Nabil Farouk', '01522334455', 'Fire and Safety Systems', 'Active'),
(5, 'Sherif Wael Amin', '01033445566', 'General Maintenance', 'Active'),
(6, 'Khaled Emad Youssef', '01144556677', 'Elevators and Escalators', 'Active');
INSERT INTO COMMERCIAL_UNIT (unit_id, floor_id, unit_number, unit_type, area_sqm, base_rent, status)
VALUES
(1, 1, 'B-001', 'Retail Shop', 42.00, 12500, 'Occupied'),
(2, 2, 'G-001', 'Fashion Store', 55.50, 15800, 'Occupied'),
(3, 3, 'F1-001', 'Electronics Store', 68.00, 18400, 'Occupied'),
(4, 4, 'F2-001', 'Cafe', 75.25, 22000, 'Occupied'),
(5, 5, 'F3-001', 'Restaurant', 90.00, 26500, 'Occupied'),
(6, 1, 'B-002', 'Pharmacy', 110.00, 29500, 'Occupied'),
(7, 2, 'G-002', 'Beauty Salon', 125.50, 32500, 'Occupied'),
(8, 3, 'F1-002', 'Service Office', 145.00, 36000, 'Occupied'),
(9, 4, 'F2-002', 'Retail Shop', 42.00, 12500, 'Reserved'),
(10, 5, 'F3-002', 'Fashion Store', 55.50, 15800, 'Reserved'),
(11, 1, 'B-003', 'Electronics Store', 68.00, 18400, 'Reserved'),
(12, 2, 'G-003', 'Cafe', 75.25, 22000, 'Reserved'),
(13, 3, 'F1-003', 'Restaurant', 90.00, 26500, 'Available'),
(14, 4, 'F2-003', 'Pharmacy', 110.00, 29500, 'Available'),
(15, 5, 'F3-003', 'Beauty Salon', 125.50, 32500, 'Available'),
(16, 1, 'B-004', 'Service Office', 145.00, 36000, 'Available'),
(17, 2, 'G-004', 'Retail Shop', 42.00, 12500, 'Available'),
(18, 3, 'F1-004', 'Fashion Store', 55.50, 15800, 'Available'),
(19, 4, 'F2-004', 'Electronics Store', 68.00, 18400, 'Available'),
(20, 5, 'F3-004', 'Cafe', 75.25, 22000, 'Available'),
(21, 1, 'B-005', 'Restaurant', 90.00, 26500, 'Available'),
(22, 2, 'G-005', 'Pharmacy', 110.00, 29500, 'Available'),
(23, 3, 'F1-005', 'Beauty Salon', 125.50, 32500, 'Available'),
(24, 4, 'F2-005', 'Service Office', 145.00, 36000, 'Available'),
(25, 5, 'F3-005', 'Retail Shop', 42.00, 12500, 'Available'),
(26, 1, 'B-006', 'Fashion Store', 55.50, 15800, 'Available'),
(27, 2, 'G-006', 'Electronics Store', 68.00, 18400, 'Available'),
(28, 3, 'F1-006', 'Cafe', 75.25, 22000, 'Available'),
(29, 4, 'F2-006', 'Restaurant', 90.00, 26500, 'Available'),
(30, 5, 'F3-006', 'Pharmacy', 110.00, 29500, 'Available'),
(31, 1, 'B-007', 'Beauty Salon', 125.50, 32500, 'Available'),
(32, 2, 'G-007', 'Service Office', 145.00, 36000, 'Available'),
(33, 3, 'F1-007', 'Retail Shop', 42.00, 12500, 'Available'),
(34, 4, 'F2-007', 'Fashion Store', 55.50, 15800, 'Available'),
(35, 5, 'F3-007', 'Electronics Store', 68.00, 18400, 'Available'),
(36, 1, 'B-008', 'Cafe', 75.25, 22000, 'Available'),
(37, 2, 'G-008', 'Restaurant', 90.00, 26500, 'Available'),
(38, 3, 'F1-008', 'Pharmacy', 110.00, 29500, 'Available'),
(39, 4, 'F2-008', 'Beauty Salon', 125.50, 32500, 'Available'),
(40, 5, 'F3-008', 'Service Office', 145.00, 36000, 'Available');
INSERT INTO LEASE_CONTRACT (lease_id, unit_id, tenant_user_id, start_date, end_date, monthly_rent, deposit_amount, status)
VALUES
(1, 1, 4, '2025-01-01', '2027-12-31', 12500.00, 25000.00, 'Active'),
(2, 2, 5, '2025-02-01', '2027-01-31', 15800.00, 31600.00, 'Active'),
(3, 3, 6, '2025-03-01', '2027-02-28', 18400.00, 36800.00, 'Active'),
(4, 4, 7, '2025-04-01', '2027-03-31', 22000.00, 44000.00, 'Active'),
(5, 5, 8, '2025-05-01', '2027-04-30', 26500.00, 53000.00, 'Active'),
(6, 6, 9, '2025-06-01', '2027-05-31', 29500.00, 59000.00, 'Active'),
(7, 7, 10, '2025-07-01', '2027-06-30', 32500.00, 65000.00, 'Active'),
(8, 8, 4, '2025-08-01', '2027-07-31', 36000.00, 72000.00, 'Active');
INSERT INTO RENT_INVOICE (invoice_id, lease_id, billing_month, rent_amount, utility_amount, total_amount, due_date, status)
VALUES
(1, 1, '2026-10-01', 12500.00, 1450.00, 13950.00, '2026-10-10', 'Paid'),
(2, 2, '2026-10-01', 15800.00, 1820.00, 17620.00, '2026-10-10', 'Paid'),
(3, 3, '2026-10-01', 18400.00, 2100.00, 20500.00, '2026-10-10', 'Unpaid'),
(4, 4, '2026-10-01', 22000.00, 2650.00, 24650.00, '2026-10-10', 'Paid'),
(5, 5, '2026-11-01', 26500.00, 3100.00, 29600.00, '2026-11-10', 'Unpaid'),
(6, 6, '2026-11-01', 29500.00, 3450.00, 32950.00, '2026-11-10', 'Paid'),
(7, 7, '2026-11-01', 32500.00, 3900.00, 36400.00, '2026-11-10', 'Unpaid'),
(8, 8, '2026-11-01', 36000.00, 4250.00, 40250.00, '2026-11-10', 'Unpaid');
INSERT INTO PAYMENT (payment_id, invoice_id, payment_date, amount, payment_method, transaction_reference, payment_status)
VALUES
(1, 1, '2026-10-08', 13950.00, 'Bank Transfer', 'MM-TRX-20261008-001', 'Completed'),
(2, 2, '2026-10-09', 17620.00, 'Credit Card', 'MM-TRX-20261009-002', 'Completed'),
(3, 4, '2026-10-10', 24650.00, 'Bank Transfer', 'MM-TRX-20261010-003', 'Completed'),
(4, 6, '2026-11-08', 32950.00, 'Cash', 'MM-TRX-20261108-004', 'Completed');
INSERT INTO UTILITY_READING (reading_id, invoice_id, utility_type, previous_reading, current_reading, consumption, reading_date)
VALUES
(1, 1, 'Electricity', 1137, 1329, 192, '2026-10-28'),
(2, 1, 'Water', 281, 300, 19, '2026-10-28'),
(3, 2, 'Electricity', 1274, 1473, 199, '2026-10-28'),
(4, 2, 'Water', 312, 332, 20, '2026-10-28'),
(5, 3, 'Electricity', 1411, 1617, 206, '2026-10-28'),
(6, 3, 'Water', 343, 364, 21, '2026-10-28'),
(7, 4, 'Electricity', 1548, 1761, 213, '2026-10-28'),
(8, 4, 'Water', 374, 396, 22, '2026-10-28'),
(9, 5, 'Electricity', 1685, 1905, 220, '2026-11-28'),
(10, 5, 'Water', 405, 428, 23, '2026-11-28'),
(11, 6, 'Electricity', 1822, 2049, 227, '2026-11-28'),
(12, 6, 'Water', 436, 460, 24, '2026-11-28'),
(13, 7, 'Electricity', 1959, 2193, 234, '2026-11-28'),
(14, 7, 'Water', 467, 492, 25, '2026-11-28'),
(15, 8, 'Electricity', 2096, 2337, 241, '2026-11-28'),
(16, 8, 'Water', 498, 524, 26, '2026-11-28');
INSERT INTO MAINTENANCE_TICKET (ticket_id, unit_id, submitted_by_user_id, technician_id, title, description, priority, status, created_at)
VALUES
(1, 1, 4, 1, 'Air conditioning not cooling', 'The store air conditioning is not reaching the required temperature.', 'High', 'In Progress', '2026-11-02 10:07:00'),
(2, 2, 5, 2, 'Lighting fault near entrance', 'Several ceiling lights near the entrance are flickering.', 'Medium', 'Resolved', '2026-11-03 11:14:00'),
(3, 3, 6, 3, 'Water leakage under sink', 'A small water leak has appeared under the service sink.', 'High', 'In Progress', '2026-11-04 12:21:00'),
(4, 4, 7, 4, 'Automatic door sensor', 'The entrance door sensor responds intermittently.', 'Medium', 'Assigned', '2026-11-05 13:28:00'),
(5, 5, 8, 5, 'Electrical socket inspection', 'A wall socket is loose and requires inspection.', 'Low', 'Resolved', '2026-11-06 14:35:00'),
(6, 6, 9, 6, 'Ceiling tile replacement', 'One ceiling tile is damaged and needs replacement.', 'Low', 'Open', '2026-11-07 15:42:00'),
(7, 7, 10, 1, 'Ventilation noise', 'Unusual noise is coming from the ventilation unit.', 'Medium', 'In Progress', '2026-11-08 16:49:00'),
(8, 8, 4, 2, 'Drain blockage', 'The floor drain is slow and needs cleaning.', 'Medium', 'Resolved', '2026-11-09 09:56:00'),
(9, 9, 5, 3, 'Emergency light check', 'The emergency light indicator is not working.', 'High', 'Assigned', '2026-11-10 10:03:00'),
(10, 10, 6, 4, 'Display lighting repair', 'The product display lighting needs repair.', 'Low', 'Open', '2026-11-11 11:10:00'),
(11, 11, 7, 5, 'Water meter inspection', 'The water meter reading appears inconsistent.', 'Medium', 'In Progress', '2026-11-12 12:17:00'),
(12, 12, 8, 6, 'Fire alarm inspection', 'A scheduled inspection of the fire alarm is required.', 'High', 'Resolved', '2026-11-13 13:24:00'),
(13, 13, 9, 1, 'Elevator door adjustment', 'The elevator door needs adjustment on this floor.', 'High', 'Assigned', '2026-11-14 14:31:00'),
(14, 14, 10, 2, 'Paint repair', 'A damaged wall section needs repainting.', 'Low', 'Open', '2026-11-15 15:38:00'),
(15, 15, 4, 3, 'Cooling unit filter', 'The cooling unit filter requires cleaning.', 'Medium', 'In Progress', '2026-11-16 16:45:00');
INSERT INTO MAINTENANCE_UPDATE (update_id, ticket_id, updated_by_user_id, status, update_note, updated_at)
VALUES
(1, 1, 1, 'In Progress', 'Initial inspection completed and the required materials were identified.', '2026-12-02 11:05:00'),
(2, 2, 2, 'Resolved', 'The maintenance team completed the repair and tested the equipment.', '2026-12-03 12:10:00'),
(3, 3, 3, 'In Progress', 'The technician inspected the issue and scheduled the required work.', '2026-12-04 13:15:00'),
(4, 4, 1, 'Assigned', 'The issue was reviewed and the tenant was updated on the next step.', '2026-12-05 14:20:00'),
(5, 5, 2, 'Resolved', 'The repair was completed and the unit manager confirmed the result.', '2026-12-06 15:25:00'),
(6, 6, 3, 'Open', 'Initial inspection completed and the required materials were identified.', '2026-12-07 16:30:00'),
(7, 7, 1, 'In Progress', 'The maintenance team completed the repair and tested the equipment.', '2026-12-08 10:35:00'),
(8, 8, 2, 'Resolved', 'The technician inspected the issue and scheduled the required work.', '2026-12-01 11:40:00'),
(9, 9, 3, 'Assigned', 'The issue was reviewed and the tenant was updated on the next step.', '2026-12-02 12:45:00'),
(10, 10, 1, 'Open', 'The repair was completed and the unit manager confirmed the result.', '2026-12-03 13:50:00'),
(11, 11, 2, 'In Progress', 'Initial inspection completed and the required materials were identified.', '2026-12-04 14:55:00'),
(12, 12, 3, 'Resolved', 'The maintenance team completed the repair and tested the equipment.', '2026-12-05 15:00:00'),
(13, 13, 1, 'Assigned', 'The technician inspected the issue and scheduled the required work.', '2026-12-06 16:05:00'),
(14, 14, 2, 'Open', 'The issue was reviewed and the tenant was updated on the next step.', '2026-12-07 10:10:00'),
(15, 15, 3, 'In Progress', 'The repair was completed and the unit manager confirmed the result.', '2026-12-08 11:15:00');
INSERT INTO STORE_PRODUCT (product_id, unit_id, product_name, sku, category, unit_price, stock_quantity, reorder_level)
VALUES
(1, 1, 'Arabica Coffee 250g', 'MM-GRO-0001', 'GROCERY', 185.00, 42, 10),
(2, 1, 'Espresso Blend 1kg', 'MM-GRO-0002', 'GROCERY', 520.00, 18, 5),
(3, 2, 'Classic Cotton T-Shirt', 'MM-APP-0003', 'APPAREL', 390.00, 35, 8),
(4, 2, 'Denim Jeans', 'MM-APP-0004', 'APPAREL', 890.00, 22, 6),
(5, 3, 'Wireless Earbuds', 'MM-ELE-0005', 'ELECTRONICS', 1250.00, 16, 4),
(6, 3, 'USB-C Charger 30W', 'MM-ELE-0006', 'ELECTRONICS', 620.00, 28, 7),
(7, 4, 'Chocolate Croissant', 'MM-BAK-0007', 'BAKERY', 65.00, 55, 15),
(8, 4, 'Butter Cookies Box', 'MM-BAK-0008', 'BAKERY', 110.00, 40, 12),
(9, 5, 'Daily Skin Moisturizer', 'MM-BEA-0009', 'BEAUTY', 245.00, 24, 6),
(10, 5, 'Sunscreen SPF 50', 'MM-BEA-0010', 'BEAUTY', 385.00, 20, 5),
(11, 6, 'Mineral Water 1.5L', 'MM-BEV-0011', 'BEVERAGES', 18.00, 120, 30),
(12, 6, 'Fresh Orange Juice', 'MM-BEV-0012', 'BEVERAGES', 45.00, 65, 15),
(13, 7, 'Notebook A5', 'MM-STA-0013', 'STATIONERY', 55.00, 70, 20),
(14, 7, 'Premium Ballpoint Pen', 'MM-STA-0014', 'STATIONERY', 35.00, 90, 25),
(15, 8, 'Chicken Sandwich', 'MM-FOO-0015', 'FOOD', 135.00, 32, 8),
(16, 8, 'Grilled Chicken Meal', 'MM-FOO-0016', 'FOOD', 225.00, 25, 6);
INSERT INTO SALES_TRANSACTION (sale_id, unit_id, recorded_by_user_id, sale_date, payment_method, total_amount)
VALUES
(1, 1, 4, '2026-11-01', 'Cash', 1595.00),
(2, 2, 5, '2026-11-03', 'Credit Card', 2450.00),
(3, 3, 6, '2026-11-06', 'Mobile Wallet', 3740.00),
(4, 4, 7, '2026-11-09', 'Bank Transfer', 305.00),
(5, 5, 8, '2026-11-12', 'Cash', 1750.00),
(6, 6, 9, '2026-11-15', 'Credit Card', 81.00),
(7, 7, 10, '2026-11-18', 'Mobile Wallet', 235.00),
(8, 8, 4, '2026-11-21', 'Bank Transfer', 765.00);
INSERT INTO SALES_TRANSACTION_DETAIL (sale_detail_id, sale_id, product_id, quantity, unit_price_at_sale, line_total)
VALUES
(1, 1, 1, 3, 185.00, 555.00),
(2, 1, 2, 2, 520.00, 1040.00),
(3, 2, 3, 4, 390.00, 1560.00),
(4, 2, 4, 1, 890.00, 890.00),
(5, 3, 5, 2, 1250.00, 2500.00),
(6, 3, 6, 2, 620.00, 1240.00),
(7, 4, 7, 3, 65.00, 195.00),
(8, 4, 8, 1, 110.00, 110.00),
(9, 5, 9, 4, 245.00, 980.00),
(10, 5, 10, 2, 385.00, 770.00),
(11, 6, 11, 2, 18.00, 36.00),
(12, 6, 12, 1, 45.00, 45.00),
(13, 7, 13, 3, 55.00, 165.00),
(14, 7, 14, 2, 35.00, 70.00),
(15, 8, 15, 4, 135.00, 540.00),
(16, 8, 16, 1, 225.00, 225.00);
INSERT INTO PROMOTION (promotion_id, unit_id, created_by_user_id, title, discount_type, discount_value, start_date, end_date, status)
VALUES
(1, 1, 1, 'Autumn Coffee Week', 'Percentage', 10.00, '2026-10-01', '2026-10-15', 'Expired'),
(2, 2, 2, 'New Season Collection', 'Percentage', 15.00, '2026-10-10', '2026-10-31', 'Expired'),
(3, 3, 3, 'Tech Essentials Offer', 'Fixed Amount', 100.00, '2026-11-01', '2026-11-15', 'Expired'),
(4, 4, 1, 'Lunch Combo Deal', 'Percentage', 12.50, '2026-11-01', '2026-12-15', 'Active'),
(5, 5, 2, 'Beauty Weekend', 'Percentage', 20.00, '2026-11-20', '2026-12-20', 'Active'),
(6, 6, 3, 'Buy More Save More', 'Percentage', 10.00, '2026-12-01', '2026-12-31', 'Active'),
(7, 7, 1, 'Back to Work Offers', 'Fixed Amount', 50.00, '2026-09-01', '2026-09-30', 'Expired'),
(8, 8, 2, 'Family Meal Promotion', 'Percentage', 8.00, '2026-12-05', '2026-12-25', 'Active');