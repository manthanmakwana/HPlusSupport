USE HPlusSport;

INSERT INTO Categories (Id, Name)
VALUES
    (1, 'Active Wear - Men'),
    (2, 'Active Wear - Women'),
    (3, 'Mineral Water'),
    (4, 'Publications'),
    (5, 'Supplements');

INSERT INTO Products (Id, CategoryId, Name, Sku, Description, Price, IsAvailable)
VALUES
    (1, 1, 'Grunge Skater Jeans', 'AWMGSJ', '', 68.00, TRUE),
    (2, 1, 'Polo Shirt', 'AWMPS', '', 35.00, TRUE),
    (3, 1, 'Skater Graphic T-Shirt', 'AWMSGT', '', 33.00, TRUE),
    (4, 1, 'Slicker Jacket', 'AWMSJ', '', 125.00, TRUE),
    (5, 1, 'Thermal Fleece Jacket', 'AWMTFJ', '', 60.00, TRUE),
    (6, 1, 'Unisex Thermal Vest', 'AWMUTV', '', 95.00, TRUE),
    (7, 1, 'V-Neck Pullover', 'AWMVNP', '', 65.00, TRUE),
    (8, 1, 'V-Neck Sweater', 'AWMVNS', '', 65.00, TRUE),
    (9, 1, 'V-Neck T-Shirt', 'AWMVNT', '', 17.00, TRUE),
    (10, 2, 'Bamboo Thermal Ski Coat', 'AWWBTSC', '', 99.00, TRUE),
    (11, 2, 'Cross-Back Training Tank', 'AWWCTT', '', 0.00, FALSE),
    (12, 2, 'Grunge Skater Jeans', 'AWWGSJ', '', 68.00, TRUE),
    (13, 2, 'Slicker Jacket', 'AWWSJ', '', 125.00, TRUE),
    (14, 2, 'Stretchy Dance Pants', 'AWWSDP', '', 55.00, TRUE),
    (15, 2, 'Ultra-Soft Tank Top', 'AWWUTT', '', 22.00, TRUE),
    (16, 2, 'Unisex Thermal Vest', 'AWWUTV', '', 95.00, TRUE),
    (17, 2, 'V-Next T-Shirt', 'AWWVNT', '', 17.00, TRUE),
    (18, 3, 'Blueberry Mineral Water', 'MWB', '', 2.80, TRUE),
    (19, 3, 'Lemon-Lime Mineral Water', 'MWLL', '', 2.80, TRUE),
    (20, 3, 'Orange Mineral Water', 'MWO', '', 2.80, TRUE),
    (21, 3, 'Peach Mineral Water', 'MWP', '', 2.80, TRUE),
    (22, 3, 'Raspberry Mineral Water', 'MWR', '', 2.80, TRUE),
    (23, 3, 'Strawberry Mineral Water', 'MWS', '', 2.80, TRUE),
    (24, 4, 'In the Kitchen with H+ Sport', 'PITK', '', 24.99, TRUE),
    (25, 5, 'Calcium 400 IU (150 tablets)', 'SC400', '', 9.99, TRUE),
    (26, 5, 'Flaxseed Oil 100 mg (90 capsules)', 'SFO100', '', 12.49, TRUE),
    (27, 5, 'Iron 65 mg (150 caplets)', 'SI65', '', 13.99, TRUE),
    (28, 5, 'Magnesium 250 mg (100 tablets)', 'SM250', '', 12.49, TRUE),
    (29, 5, 'Multi-Vitamin (90 capsules)', 'SMV', '', 9.99, TRUE),
    (30, 5, 'Vitamin A 10,000 IU (125 caplets)', 'SVA', '', 11.99, TRUE),
    (31, 5, 'Vitamin B-Complex (100 caplets)', 'SVB', '', 12.99, TRUE),
    (32, 5, 'Vitamin C 1000 mg (100 tablets)', 'SVC', '', 9.99, TRUE),
    (33, 5, 'Vitamin D3 1000 IU (100 tablets)', 'SVD3', '', 12.49, TRUE);
