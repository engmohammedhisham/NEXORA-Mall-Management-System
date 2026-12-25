USE [MallManagementDB];
CREATE TABLE [USER](
    user_id INTEGER NOT NULL,
    full_name VARCHAR(100) NOT NULL,
    email VARCHAR(120) NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    role VARCHAR(30) NOT NULL,
    phone VARCHAR(20),
    status VARCHAR(20) NOT NULL,
    PRIMARY KEY (user_id),
    UNIQUE (email)
);
CREATE TABLE MALL_FLOOR(
    floor_id INTEGER NOT NULL,
    floor_name VARCHAR(50) NOT NULL,
    floor_number INTEGER NOT NULL,
    zone VARCHAR(50),
    PRIMARY KEY (floor_id)
);
CREATE TABLE TECHNICIAN(
    technician_id INTEGER NOT NULL,
    full_name VARCHAR(100) NOT NULL,
    phone VARCHAR(20),
    specialization VARCHAR(60),
    status VARCHAR(20),
    PRIMARY KEY (technician_id)
);
CREATE TABLE COMMERCIAL_UNIT(
    unit_id INTEGER NOT NULL,
    floor_id INTEGER NOT NULL,
    unit_number VARCHAR(15) NOT NULL,
    unit_type VARCHAR(50),
    area_sqm DECIMAL(8,2),
    base_rent DECIMAL(10,2),
    status VARCHAR(20),
    PRIMARY KEY (unit_id),
    FOREIGN KEY (floor_id) REFERENCES MALL_FLOOR(floor_id)
);
CREATE TABLE LEASE_CONTRACT(
    lease_id INTEGER NOT NULL,
    unit_id INTEGER NOT NULL,
    tenant_user_id INTEGER NOT NULL,
    start_date DATE,
    end_date DATE,
    monthly_rent DECIMAL(10,2),
    deposit_amount DECIMAL(10,2),
    status VARCHAR(20),
    PRIMARY KEY (lease_id),
    FOREIGN KEY (unit_id) REFERENCES COMMERCIAL_UNIT(unit_id),
    FOREIGN KEY (tenant_user_id) REFERENCES [USER](user_id)
);
CREATE TABLE RENT_INVOICE(
    invoice_id INTEGER NOT NULL,
    lease_id INTEGER NOT NULL,
    billing_month DATE,
    rent_amount DECIMAL(10,2),
    utility_amount DECIMAL(10,2),
    total_amount DECIMAL(10,2),
    due_date DATE,
    status VARCHAR(20),
    PRIMARY KEY (invoice_id),
    FOREIGN KEY (lease_id) REFERENCES LEASE_CONTRACT(lease_id)
);
CREATE TABLE PAYMENT(
    payment_id INTEGER NOT NULL,
    invoice_id INTEGER NOT NULL,
    payment_date DATE,
    amount DECIMAL(10,2),
    payment_method VARCHAR(30),
    transaction_reference VARCHAR(50),
    payment_status VARCHAR(20),
    PRIMARY KEY (payment_id),
    UNIQUE (transaction_reference),
    FOREIGN KEY (invoice_id) REFERENCES RENT_INVOICE(invoice_id)
);
CREATE TABLE UTILITY_READING(
    reading_id INTEGER NOT NULL,
    invoice_id INTEGER NOT NULL,
    utility_type VARCHAR(30),
    previous_reading DECIMAL(12,2),
    current_reading DECIMAL(12,2),
    consumption DECIMAL(12,2),
    reading_date DATE,
    PRIMARY KEY (reading_id),
    FOREIGN KEY (invoice_id) REFERENCES RENT_INVOICE(invoice_id)
);
CREATE TABLE MAINTENANCE_TICKET(
    ticket_id INTEGER NOT NULL,
    unit_id INTEGER NOT NULL,
    submitted_by_user_id INTEGER NOT NULL,
    technician_id INTEGER,
    title VARCHAR(100),
    description VARCHAR(500),
    priority VARCHAR(20),
    status VARCHAR(20),
    created_at CHAR(19),
    PRIMARY KEY (ticket_id),
    FOREIGN KEY (unit_id) REFERENCES COMMERCIAL_UNIT(unit_id),
    FOREIGN KEY (submitted_by_user_id) REFERENCES [USER](user_id),
    FOREIGN KEY (technician_id) REFERENCES TECHNICIAN(technician_id)
);
CREATE TABLE MAINTENANCE_UPDATE(
    update_id INTEGER NOT NULL,
    ticket_id INTEGER NOT NULL,
    updated_by_user_id INTEGER NOT NULL,
    status VARCHAR(20),
    update_note VARCHAR(500),
    updated_at CHAR(19),
    PRIMARY KEY (update_id),
    FOREIGN KEY (ticket_id) REFERENCES MAINTENANCE_TICKET(ticket_id),
    FOREIGN KEY (updated_by_user_id) REFERENCES [USER](user_id)
);
CREATE TABLE STORE_PRODUCT(
    product_id INTEGER NOT NULL,
    unit_id INTEGER NOT NULL,
    product_name VARCHAR(100),
    sku VARCHAR(30),
    category VARCHAR(50),
    unit_price DECIMAL(10,2),
    stock_quantity INTEGER,
    reorder_level INTEGER,
    PRIMARY KEY (product_id),
    UNIQUE (sku),
    FOREIGN KEY (unit_id) REFERENCES COMMERCIAL_UNIT(unit_id)
);
CREATE TABLE SALES_TRANSACTION(
    sale_id INTEGER NOT NULL,
    unit_id INTEGER NOT NULL,
    recorded_by_user_id INTEGER NOT NULL,
    sale_date DATE,
    payment_method VARCHAR(30),
    total_amount DECIMAL(10,2),
    PRIMARY KEY (sale_id),
    FOREIGN KEY (unit_id) REFERENCES COMMERCIAL_UNIT(unit_id),
    FOREIGN KEY (recorded_by_user_id) REFERENCES [USER](user_id)
);
CREATE TABLE SALES_TRANSACTION_DETAIL(
    sale_detail_id INTEGER NOT NULL,
    sale_id INTEGER NOT NULL,
    product_id INTEGER NOT NULL,
    quantity INTEGER,
    unit_price_at_sale DECIMAL(10,2),
    line_total DECIMAL(10,2),
    PRIMARY KEY (sale_detail_id),
    FOREIGN KEY (sale_id) REFERENCES SALES_TRANSACTION(sale_id),
    FOREIGN KEY (product_id) REFERENCES STORE_PRODUCT(product_id)
);
CREATE TABLE PROMOTION(
    promotion_id INTEGER NOT NULL,
    unit_id INTEGER NOT NULL,
    created_by_user_id INTEGER NOT NULL,
    title VARCHAR(100),
    discount_type VARCHAR(20),
    discount_value DECIMAL(10,2),
    start_date DATE,
    end_date DATE,
    status VARCHAR(20),
    PRIMARY KEY (promotion_id),
    FOREIGN KEY (unit_id) REFERENCES COMMERCIAL_UNIT(unit_id),
    FOREIGN KEY (created_by_user_id) REFERENCES [USER](user_id)
);
