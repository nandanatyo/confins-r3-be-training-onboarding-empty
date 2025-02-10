DO $$
DECLARE
    iVal VARCHAR(500) := '100';
    user_crt VARCHAR(50) := 'admin';
    user_upd VARCHAR(50) := 'admin';
    dtm_crt TIMESTAMP := NOW();
    dtm_upd TIMESTAMP := NOW();
BEGIN
    INSERT INTO room_type (room_type_name, is_active, usr_crt, usr_upd, dtm_crt, dtm_upd, integrity_value) 
    VALUES 
    ('Deluxe', 1, user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    ('Twin', 1, user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    ('Suite', 1, user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    ('Standard', 1, user_crt, user_upd, dtm_crt, dtm_upd, iVal),
    ('Presidential', 1, user_crt, user_upd, dtm_crt, dtm_upd, iVal);
END $$;
