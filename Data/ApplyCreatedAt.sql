-- Apply once to the existing ASM1/Lab 5 database.
USE `gam106_game`;

ALTER TABLE `Accounts` ADD `CreatedAt` datetime(6) NULL;

ALTER TABLE `Characters` ADD `CreatedAt` datetime(6) NULL;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261128000000_AddCreatedAt', '8.0.13');
