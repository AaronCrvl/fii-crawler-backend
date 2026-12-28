-- A coluna SENHA passa a guardar o hash da senha, que não cabe em 50 caracteres.
-- Senhas gravadas antes em texto puro deixam de funcionar: recrie esses usuários pela api.
ALTER TABLE Usuario ALTER COLUMN SENHA VARCHAR(200)
