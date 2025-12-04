-- Sample User
INSERT INTO `Users` (Username, PasswordHash, Balance) 
VALUES ('testuser', 'cGFzc3dvcmQ=', 1000);

-- Sample Wallet
INSERT INTO `Wallets` (UserId, CurrencyCode, Amount)
VALUES (1, 'USD', 0);

-- Sample Transaction
INSERT INTO `Transactions` (UserId, CurrencyCode, Amount, Rate, Type)
VALUES (1, 'USD', 0, 0, 'BUY');

-- Sample ExchangeRates
INSERT INTO `ExchangeRates` (CurrencyCode, Rate, Date)
VALUES ('USD', 4.25, '2025-11-19'),
       ('EUR', 4.60, '2025-11-19');
