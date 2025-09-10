using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace EosGerencimento
{
    public static class PostgresRepository
    {
        private const string ProviderName = "Npgsql";
        private const string DefaultConnectionString = "Host=localhost;Port=5432;Database=EosForms;Username=postgres;Password=Silami2015;Pooling=true";

        private static DbConnection CreateOpenConnection()
        {
            var factory = DbProviderFactories.GetFactory(ProviderName);
            var conn = factory.CreateConnection();
            if (conn == null) throw new InvalidOperationException("Failed to create a DbConnection.");
            conn.ConnectionString = DefaultConnectionString;
            conn.Open();
            return conn;
        }

        private static void EnsureTables(DbConnection conn)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS produtos (
                    nome TEXT PRIMARY KEY,
                    quantidade INTEGER NOT NULL,
                    valor NUMERIC(18,2) NOT NULL
                );

                CREATE TABLE IF NOT EXISTS entradas (
                    id SERIAL PRIMARY KEY,
                    nome TEXT NOT NULL,
                    quantidade INTEGER NOT NULL,
                    datahora TIMESTAMP NOT NULL
                );

                CREATE TABLE IF NOT EXISTS saidas (
                    id SERIAL PRIMARY KEY,
                    nome TEXT NOT NULL,
                    quantidade INTEGER NOT NULL,
                    valor NUMERIC(18,2) NOT NULL,
                    datahora TIMESTAMP NOT NULL
                );
                ";
                cmd.ExecuteNonQuery();
            }
        }

        public static void SaveAll(
            Dictionary<string, int> estoqueAtual,
            Dictionary<string, decimal> valorAtual,
            IList<Entrada> historicoEntradas,
            IList<Saida> historicoSaidas)
        {
            if (estoqueAtual == null) throw new ArgumentNullException(nameof(estoqueAtual));
            if (valorAtual == null) throw new ArgumentNullException(nameof(valorAtual));
            if (historicoEntradas == null) throw new ArgumentNullException(nameof(historicoEntradas));
            if (historicoSaidas == null) throw new ArgumentNullException(nameof(historicoSaidas));

            using (var conn = CreateOpenConnection())
            using (var tx = conn.BeginTransaction())
            {
                EnsureTables(conn);

                foreach (var kv in estoqueAtual)
                {
                    var nome = kv.Key;
                    var qtd = kv.Value;
                    var val = valorAtual.ContainsKey(nome) ? valorAtual[nome] : 0m;

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = @"
                            INSERT INTO produtos(nome, quantidade, valor)
                            VALUES (@nome, @quantidade, @valor)
                            ON CONFLICT (nome) DO UPDATE
                            SET quantidade = EXCLUDED.quantidade,
                                valor = EXCLUDED.valor;";

                        var p1 = cmd.CreateParameter(); p1.ParameterName = "@nome"; p1.Value = nome; cmd.Parameters.Add(p1);
                        var p2 = cmd.CreateParameter(); p2.ParameterName = "@quantidade"; p2.Value = qtd; cmd.Parameters.Add(p2);
                        var p3 = cmd.CreateParameter(); p3.ParameterName = "@valor"; p3.Value = val; cmd.Parameters.Add(p3);
                        cmd.ExecuteNonQuery();
                    }
                }

                foreach (var e in historicoEntradas)
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "INSERT INTO entradas(nome, quantidade, datahora) VALUES (@n, @q, @d)";
                        var p1 = cmd.CreateParameter(); p1.ParameterName = "@n"; p1.Value = e.Nome; cmd.Parameters.Add(p1);
                        var p2 = cmd.CreateParameter(); p2.ParameterName = "@q"; p2.Value = e.Quantidade; cmd.Parameters.Add(p2);
                        var p3 = cmd.CreateParameter(); p3.ParameterName = "@d"; p3.Value = e.DataHora; cmd.Parameters.Add(p3);
                        cmd.ExecuteNonQuery();
                    }
                }

                foreach (var s in historicoSaidas)
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "INSERT INTO saidas(nome, quantidade, valor, datahora) VALUES (@n, @q, @v, @d)";
                        var p1 = cmd.CreateParameter(); p1.ParameterName = "@n"; p1.Value = s.Nome; cmd.Parameters.Add(p1);
                        var p2 = cmd.CreateParameter(); p2.ParameterName = "@q"; p2.Value = s.Quantidade; cmd.Parameters.Add(p2);
                        var p3 = cmd.CreateParameter(); p3.ParameterName = "@v"; p3.Value = s.Valor; cmd.Parameters.Add(p3);
                        var p4 = cmd.CreateParameter(); p4.ParameterName = "@d"; p4.Value = s.DataHora; cmd.Parameters.Add(p4);
                        cmd.ExecuteNonQuery();
                    }
                }

                tx.Commit();
            }
        }

        public static void LoadAll(
            out Dictionary<string, int> estoqueAtual,
            out Dictionary<string, decimal> valorAtual,
            out List<Entrada> historicoEntradas,
            out List<Saida> historicoSaidas)
        {
            estoqueAtual = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            valorAtual = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            historicoEntradas = new List<Entrada>();
            historicoSaidas = new List<Saida>();

            using (var conn = CreateOpenConnection())
            {
                EnsureTables(conn);

                // Produtos
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT nome, quantidade, valor FROM produtos";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var nome = reader.GetString(0);
                            var qtd = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                            var val = reader.IsDBNull(2) ? 0m : reader.GetDecimal(2);
                            estoqueAtual[nome] = qtd;
                            valorAtual[nome] = val;
                        }
                    }
                }

                // Entradas
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT nome, quantidade, datahora FROM entradas ORDER BY datahora";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var nome = reader.GetString(0);
                            var qtd = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                            var dt = reader.IsDBNull(2) ? DateTime.Now : reader.GetDateTime(2);
                            historicoEntradas.Add(new Entrada(nome, qtd)
                            {
                                // DataHora é somente get; usamos o construtor que define Now
                            });
                        }
                    }
                }

                // Saídas
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT nome, quantidade, valor, datahora FROM saidas ORDER BY datahora";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var nome = reader.GetString(0);
                            var qtd = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                            var val = reader.IsDBNull(2) ? 0m : reader.GetDecimal(2);
                            var dt = reader.IsDBNull(3) ? DateTime.Now : reader.GetDateTime(3);
                            historicoSaidas.Add(new Saida(nome, qtd, val)
                            {
                                // DataHora é somente get; usamos o construtor que define Now
                            });
                        }
                    }
                }
            }
        }
    }
}
