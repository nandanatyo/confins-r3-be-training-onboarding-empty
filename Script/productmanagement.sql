DO $$
DECLARE
    iVal VARCHAR(500) := '100';
    user_crt VARCHAR(50) := 'admin';
    user_upd VARCHAR(50) := 'admin';
    dtm_crt TIMESTAMP := NOW();
    dtm_upd TIMESTAMP := NOW();
    -- Category
    electronics_id INT;
    fashion_id INT;
    home_appliances_id INT;
    sports_id INT;
    footwear_id INT;
    -- RefIdentityType
    id_ktp INT;
    id_sim INT;
    id_passport INT;
    id_npwp INT;
    id_kitas INT;
    -- Customer
    cust1_id INT;
    cust2_id INT;
    cust3_id INT;
    cust4_id INT;
    cust5_id INT;
    -- OrderH
    order1_id INT;
    order2_id INT;
    order3_id INT;
    order4_id INT;
    order5_id INT;
    -- Product
    prod1_id INT;
    prod2_id INT;
    prod3_id INT;
    prod4_id INT;
    prod5_id INT;
    -- RefAddr
    addr001_id INT;
    addr002_id INT;
    addr003_id INT;
    addr004_id INT;
    addr005_id INT;
BEGIN
    -- Memastikan index table dimulai dari satu 
    TRUNCATE TABLE ref_identity_type, ref_addr, cust, category, product, order_h, order_d, wishlist, cust_addr RESTART IDENTITY CASCADE;

    -- Insert Ke Table RefAddr
    INSERT INTO ref_addr (ref_addr_code, ref_addr_name, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('ADDR001', 'Jakarta Pusat', user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING ref_addr_id INTO addr001_id;
    
    INSERT INTO ref_addr (ref_addr_code, ref_addr_name, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('ADDR002', 'Surabaya Timur', user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING ref_addr_id INTO addr002_id;
    
    INSERT INTO ref_addr (ref_addr_code, ref_addr_name, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('ADDR003', 'Bandung Barat', user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING ref_addr_id INTO addr003_id;
    
    INSERT INTO ref_addr (ref_addr_code, ref_addr_name, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('ADDR004', 'Medan Kota', user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING ref_addr_id INTO addr004_id;
    
    INSERT INTO ref_addr (ref_addr_code, ref_addr_name, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('ADDR005', 'Yogyakarta Selatan', user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING ref_addr_id INTO addr005_id;

    -- Insert Ke Table RefBank
    INSERT INTO ref_bank (bank_name, bank_branch, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES
    ('BCA', 'Jakarta', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    ('Mandiri', 'Surabaya', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    ('BNI', 'Bandung', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    ('BRI', 'Medan', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    ('CIMB', 'Yogyakarta', user_crt, user_upd, dtm_crt, dtm_upd, iVal);

    -- Insert Ke Table RefIdentityType
    INSERT INTO ref_identity_type (identity_type_code, identity_type_name, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('KTP', 'Kartu Tanda Penduduk', user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING ref_identity_type_id INTO id_ktp;
    
    INSERT INTO ref_identity_type (identity_type_code, identity_type_name, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('SIM', 'Surat Izin Mengemudi', user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING ref_identity_type_id INTO id_sim;
    
    INSERT INTO ref_identity_type (identity_type_code, identity_type_name, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('PASSPORT', 'Paspor', user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING ref_identity_type_id INTO id_passport;
    
    INSERT INTO ref_identity_type (identity_type_code, identity_type_name, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('NPWP', 'Nomor Pokok Wajib Pajak', user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING ref_identity_type_id INTO id_npwp;
    
    INSERT INTO ref_identity_type (identity_type_code, identity_type_name, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('KITAS', 'Kartu Izin Tinggal Terbatas', user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING ref_identity_type_id INTO id_kitas;

    -- Insert Ke Table Category
    INSERT INTO category (category_name, is_parent, parent_id, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('Electronics', TRUE, NULL, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING category_id INTO electronics_id;
    
    INSERT INTO category (category_name, is_parent, parent_id, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('Fashion', TRUE, NULL, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING category_id INTO fashion_id;
    
    INSERT INTO category (category_name, is_parent, parent_id, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('Home Appliances', TRUE, NULL, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING category_id INTO home_appliances_id;
    
    INSERT INTO category (category_name, is_parent, parent_id, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('Sports', TRUE, NULL, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING category_id INTO sports_id;
    
    -- Insert Child Category
    INSERT INTO category (category_name, is_parent, parent_id, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('Footwear', FALSE, fashion_id, user_crt, user_upd, dtm_crt, dtm_upd, iVal)
    RETURNING category_id INTO footwear_id;

    -- Insert Ke Table Customer
    INSERT INTO cust (cust_full_name, dob, bank_name, bank_branch, bank_account_no, id_no, gender, is_married, ref_identity_type_id, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('John Doe', '1990-01-15', 'BCA', 'Jakarta', '1234567890', 'ID12345', 'M', TRUE, id_ktp, user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING cust_id INTO cust1_id;
    
    INSERT INTO cust (cust_full_name, dob, bank_name, bank_branch, bank_account_no, id_no, gender, is_married, ref_identity_type_id, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('Jane Smith', '1985-06-20', 'Mandiri', 'Surabaya', '9876543210', 'ID67890', 'F', FALSE, id_sim, user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING cust_id INTO cust2_id;
    
    INSERT INTO cust (cust_full_name, dob, bank_name, bank_branch, bank_account_no, id_no, gender, is_married, ref_identity_type_id, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('Michael Brown', '1992-09-10', 'BNI', 'Bandung', '1122334455', 'ID11223', 'M', TRUE, id_passport, user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING cust_id INTO cust3_id;
    
    INSERT INTO cust (cust_full_name, dob, bank_name, bank_branch, bank_account_no, id_no, gender, is_married, ref_identity_type_id, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('Sarah Lee', '1995-03-25', 'BRI', 'Medan', '5566778899', 'ID44556', 'F', FALSE, id_ktp, user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING cust_id INTO cust4_id;
    
    INSERT INTO cust (cust_full_name, dob, bank_name, bank_branch, bank_account_no, id_no, gender, is_married, ref_identity_type_id, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('David Wilson', '1988-12-05', 'CIMB', 'Yogyakarta', '6677889900', 'ID77889', 'M', TRUE, id_sim, user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING cust_id INTO cust5_id;
   
    -- Insert Ke Table Product
    INSERT INTO product (product_code, product_name, category_id, price, stock, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('PROD001', 'iPhone 14', electronics_id, 15000000.00, 10, user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING product_id INTO prod1_id;
    
    INSERT INTO product (product_code, product_name, category_id, price, stock, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('PROD002', 'MacBook Air', electronics_id, 20000000.00, 5, user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING product_id INTO prod2_id;
    
    INSERT INTO product (product_code, product_name, category_id, price, stock, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('PROD003', 'Nike Air Max', footwear_id, 2500000.00, 8, user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING product_id INTO prod3_id;
    
    INSERT INTO product (product_code, product_name, category_id, price, stock, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('PROD004', 'Samsung TV', home_appliances_id, 5000000.00, 7, user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING product_id INTO prod4_id;
    
    INSERT INTO product (product_code, product_name, category_id, price, stock, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES ('PROD005', 'Adidas Ultraboost', footwear_id, 1800000.00, 5, user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING product_id INTO prod5_id;
    
    -- Insert Ke Table OrderH
    INSERT INTO order_h (cust_id, order_no, order_dt, total_amount, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES (cust1_id, 'ORD250206001', '2024-01-01', 25000000.00, user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING order_h_id INTO order1_id;
    
    INSERT INTO order_h (cust_id, order_no, order_dt, total_amount, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES (cust2_id, 'ORD250206002', '2024-01-02', 1800000.00, user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING order_h_id INTO order2_id;
    
    INSERT INTO order_h (cust_id, order_no, order_dt, total_amount, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES (cust3_id, 'ORD250206003', '2024-01-03', 15000000.00, user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING order_h_id INTO order3_id;
    
    INSERT INTO order_h (cust_id, order_no, order_dt, total_amount, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES (cust4_id, 'ORD250206004', '2024-01-04', 5000000.00, user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING order_h_id INTO order4_id;
    
    INSERT INTO order_h (cust_id, order_no, order_dt, total_amount, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES (cust5_id, 'ORD250206005', '2024-01-05', 20000000.00, user_crt, user_upd, dtm_crt, dtm_upd, iVal) RETURNING order_h_id INTO order5_id;

   -- Insert Ke Table OrderD
    INSERT INTO order_d (order_h_id, product_id, qty, subtotal, notes, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES
    (order1_id, prod1_id, 2, 20000000.00, 'Laptop for office use', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    (order2_id, prod2_id, 5, 3600000.00, 'Running shoes', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    (order3_id, prod3_id, 1, 15000000.00, 'iPhone purchase', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    (order4_id, prod4_id, 1, 5000000.00, 'New TV for home', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    (order5_id, prod5_id, 2, 5000000.00, 'Two pairs of sneakers', user_crt, user_upd, dtm_crt, dtm_upd, iVal);

    -- Insert Ke Table Wishlist
    INSERT INTO wishlist (cust_id, product_id, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES
    (cust1_id, prod1_id, user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    (cust2_id, prod2_id, user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    (cust3_id, prod3_id, user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    (cust4_id, prod4_id, user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    (cust5_id, prod5_id, user_crt, user_upd, dtm_crt, dtm_upd, iVal);

    -- Insert Ke Table Shipping
    INSERT INTO shipping (order_h_id, shipping_dt, receiver_name, shipping_stat, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES
    (order1_id, '2024-01-06', 'John Doe', 'SH001', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    (order2_id, '2024-01-07', 'Jane Smith', 'SH002', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    (order3_id, '2024-01-08', 'Michael Brown', 'SH003', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    (order4_id, '2024-01-09', 'Sarah Lee', 'SH004', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    (order5_id, '2024-01-10', 'David Wilson', 'SH005', user_crt, user_upd, dtm_crt, dtm_upd, iVal);

    -- Insert Ke Table CustAddr
    INSERT INTO cust_addr (cust_id, ref_addr_id, address, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES
    (cust1_id, addr001_id, 'Jl. Sudirman No.10, Jakarta', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    (cust2_id, addr002_id, 'Jl. Ahmad Yani No.25, Surabaya', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    (cust3_id, addr003_id, 'Jl. Pasteur No.15, Bandung', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    (cust4_id, addr004_id, 'Jl. Gatot Subroto No.5, Medan', user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    (cust5_id, addr005_id, 'Jl. Malioboro No.50, Yogyakarta', user_crt, user_upd, dtm_crt, dtm_upd, iVal);

    -- Insert Ke Table MasterSequence
    INSERT INTO master_sequence (master_seq_code, sequence_name, sequence_no, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES
    ('ORD', 'Order Master Sequence', 6, user_crt, user_upd, dtm_crt, dtm_upd, iVal);
END $$;
