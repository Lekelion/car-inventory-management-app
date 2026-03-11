BEGIN TRANSACTION;

-- Start clean
DROP TABLE IF EXISTS CarItem;
DROP TABLE IF EXISTS CarUser;

-- Recreate
CREATE TABLE CarItem (
    Id          INTEGER PRIMARY KEY,
    Make        TEXT    NOT NULL,
    Model       TEXT    NOT NULL,
    Year        INTEGER NOT NULL CHECK (Year >= 1886 AND Year <= 2025),
    Color       TEXT    NOT NULL,
    Price       REAL    NOT NULL CHECK (Price >= 1000 AND Price <= 1000000),
    IsElectric  INTEGER NOT NULL CHECK (IsElectric IN (0, 1))
);

CREATE INDEX IX_Car_Make ON CarItem(Make);

CREATE TABLE CarUser (
    Id INTEGER PRIMARY KEY,
    UserName TEXT NOT NULL UNIQUE,
    PasswordHash TEXT NOT NULL,
    IsAdmin INTEGER NOT NULL DEFAULT 0
);

-- Reseed with 23 cars
INSERT INTO CarItem (Id, Make, Model, Year, Color, Price, IsElectric) VALUES
(1, 'Toyota', 'Camry', 2023, 'Silver', 26500.00, 0),
(2, 'Honda', 'Civic', 2024, 'Blue', 24500.00, 0),
(3, 'Ford', 'Mustang', 2023, 'Red', 35200.00, 0),
(4, 'Tesla', 'Model 3', 2024, 'White', 42990.00, 1),
(5, 'Chevrolet', 'Silverado', 2023, 'Black', 38500.00, 0),
(6, 'BMW', 'X5', 2024, 'Gray', 61500.00, 0),
(7, 'Audi', 'A4', 2023, 'Black', 41900.00, 0),
(8, 'Hyundai', 'Tucson', 2024, 'Green', 28900.00, 0),
(9, 'Kia', 'Sorento', 2023, 'White', 32500.00, 0),
(10, 'Nissan', 'Altima', 2024, 'Blue', 27200.00, 0),
(11, 'Mercedes', 'C-Class', 2023, 'Silver', 43800.00, 0),
(12, 'Volkswagen', 'Jetta', 2024, 'Red', 22900.00, 0),
(13, 'Subaru', 'Outback', 2023, 'Green', 28900.00, 0),
(14, 'Mazda', 'CX-5', 2024, 'Gray', 29500.00, 0),
(15, 'Lexus', 'RX', 2023, 'White', 48500.00, 0),
(16, 'Jeep', 'Wrangler', 2024, 'Yellow', 35500.00, 0),
(17, 'Ram', '1500', 2023, 'Black', 38900.00, 0),
(18, 'GMC', 'Sierra', 2024, 'Red', 42500.00, 0),
(19, 'Volvo', 'XC90', 2023, 'Blue', 53900.00, 0),
(20, 'Porsche', 'Cayenne', 2024, 'Black', 72900.00, 0),
(21, 'Rivian', 'R1T', 2024, 'Green', 73000.00, 1),
(22, 'Ford', 'F-150 Lightning', 2024, 'White', 54900.00, 1),
(23, 'Chevrolet', 'Bolt EV', 2023, 'Blue', 26500.00, 1);

-- Sample users (admin and regular user)
INSERT INTO CarUser (UserName, PasswordHash, IsAdmin) VALUES
( 'admin', 'AQAAAAEAACcQAAAAEIvPIfP+zI00ugSCJlpKZ6oaMIokNKo0WEepXqmI9o6OFiFLQ0Hd1KScDMViR+tYqg==', 1),
('user', 'AQAAAAEAACcQAAAAEArcmOfYqm+Wcrx1gz/t9/EkTKvy4RaZHY4eodMuk4R7N38trZCglc6j1qJqch2LYA==', 0);

COMMIT;