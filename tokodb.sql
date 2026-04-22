CREATE TABLE categories (
    id SERIAL PRIMARY KEY,
    nama VARCHAR(100),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE products (
    id SERIAL PRIMARY KEY,
    nama VARCHAR(100),
    harga INT,
    stok INT,
    kategori_id INT REFERENCES categories(id),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE transactions (
    id SERIAL PRIMARY KEY,
    product_id INT REFERENCES products(id),
    jumlah INT,
    total_harga INT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_products_kategori ON products(kategori_id);
CREATE INDEX idx_transactions_product ON transactions(product_id);

INSERT INTO categories (nama) VALUES
('Makanan'),
('Minuman'),
('Snack'),
('Elektronik'),
('Kebutuhan Rumah');

INSERT INTO products (nama, harga, stok, kategori_id) VALUES
('Nasi Goreng', 15000, 20, 1),
('Mie Ayam', 12000, 15, 1),
('Es Teh', 5000, 30, 2),
('Kopi Hitam', 8000, 25, 2),
('Keripik Kentang', 10000, 40, 3);

INSERT INTO transactions (product_id, jumlah, total_harga) VALUES
(1, 2, 30000),
(2, 1, 12000),
(3, 3, 15000),
(4, 2, 16000),
(5, 5, 50000);