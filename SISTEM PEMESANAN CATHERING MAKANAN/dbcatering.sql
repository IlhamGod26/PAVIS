
CREATE DATABASE IF NOT EXISTS dbcatering;
USE dbcatering;

CREATE TABLE IF NOT EXISTS tbuser (
    id_user INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL,
    nama_lengkap VARCHAR(100) NOT NULL,
    role ENUM('admin','kasir') NOT NULL
);

INSERT INTO tbuser (username, password, nama_lengkap, role) VALUES
('admin', 'admin123', 'Administrator', 'admin'),
('kasir', 'kasir123', 'Kasir Utama', 'kasir');

CREATE TABLE IF NOT EXISTS tbmenu (
    id_menu INT AUTO_INCREMENT PRIMARY KEY,
    nama_menu VARCHAR(100) NOT NULL,
    kategori VARCHAR(50) NOT NULL,
    harga DECIMAL(10,2) NOT NULL
);

INSERT INTO tbmenu (nama_menu, kategori, harga) VALUES
('Nasi Box Ayam Goreng', 'Paket Nasi Box', 25000),
('Snack Box 1', 'Paket Snack Box', 15000),
('Paket Prasmanan Standar', 'Paket Prasmanan', 35000);

CREATE TABLE IF NOT EXISTS tbpelanggan (
    id_pelanggan INT AUTO_INCREMENT PRIMARY KEY,
    nama_pelanggan VARCHAR(100) NOT NULL,
    no_hp VARCHAR(20),
    alamat TEXT
);

CREATE TABLE IF NOT EXISTS tbpesanan (
    id_pesanan INT AUTO_INCREMENT PRIMARY KEY,
    id_pelanggan INT NOT NULL,
    tanggal_pesan DATE NOT NULL,
    total DECIMAL(12,2) NOT NULL DEFAULT 0,
    id_user INT NOT NULL,
    FOREIGN KEY (id_pelanggan) REFERENCES tbpelanggan(id_pelanggan)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    FOREIGN KEY (id_user) REFERENCES tbuser(id_user)
        ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS tbdetailpesanan (
    id_detail INT AUTO_INCREMENT PRIMARY KEY,
    id_pesanan INT NOT NULL,
    id_menu INT NOT NULL,
    jumlah INT NOT NULL,
    harga DECIMAL(10,2) NOT NULL,
    subtotal DECIMAL(12,2) NOT NULL,
    FOREIGN KEY (id_pesanan) REFERENCES tbpesanan(id_pesanan)
        ON UPDATE CASCADE ON DELETE CASCADE,
    FOREIGN KEY (id_menu) REFERENCES tbmenu(id_menu)
        ON UPDATE CASCADE ON DELETE RESTRICT
);
