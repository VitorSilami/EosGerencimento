using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EosGerencimento
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            PopularComboBoxCafes();
            GerarGradeListViewProdutos();
            InicializarEstoqueComProdutosZerados();
            btREMOVER.Visible = false;
            btATUALIZAR.Visible = false;

            btADICIONAR.FlatStyle = FlatStyle.Flat;
            btADICIONAR.FlatAppearance.BorderColor = Color.FromArgb(90, 160, 90); // contorno mais escuro
            btADICIONAR.FlatAppearance.BorderSize = 1;
            Color verdePastoso = Color.FromArgb(120, 200, 120);

            lvENTRADAS.Visible = false;
            lvSAIDAS.Visible = false;

            labelValor.Visible = false;
            numVALOR.Visible = false;

            lvPRODUTOS.BackColor = Color.FromArgb(210, 180, 140);

            // Cor do texto (recomendo um marrom escuro para contraste)
            lvPRODUTOS.ForeColor = Color.FromArgb(60, 30, 10);

            //ENTRADA: esconder valor da listview
            lvPRODUTOS.Columns[2].Width = 0;
            lvPRODUTOS.Columns[3].Width = 0; // esconde Data/Hora


            // Tenta carregar do PostgreSQL
            try
            {
                PostgresRepository.LoadAll(out var est, out var val, out var histEnt, out var histSai);
                // Mescla com os produtos pré-carregados (mantém todos)
                foreach (var kv in est)
                {
                    estoqueAtual[kv.Key] = kv.Value;
                }
                foreach (var kv in val)
                {
                    valorAtual[kv.Key] = kv.Value;
                }
                historicoEntradas = histEnt;
                historicoSaidas = histSai;

                // Reconstrói lista de saídas a partir do histórico
                listaSaidas.Clear();
                foreach (var s in historicoSaidas)
                {
                    var itemSaida = new ListViewItem(s.Nome);
                    itemSaida.SubItems.Add(s.Quantidade.ToString());
                    itemSaida.SubItems.Add(s.Valor.ToString("F2"));
                    itemSaida.SubItems.Add(s.DataHora.ToString("g"));
                    listaSaidas.Add(itemSaida);
                }

                AtualizarListView("ENTRADA");
            }
            catch
            {
                // Sem banco configurado/instalado ainda; segue com dados em memória
            }
        }
        private List<ListViewItem> listaEntradas = new List<ListViewItem>();
        private List<ListViewItem> listaSaidas = new List<ListViewItem>();
        private List<Entrada> historicoEntradas = new List<Entrada>();
        private List<Saida> historicoSaidas = new List<Saida>();
        private Dictionary<string, Produto> estoque = new Dictionary<string, Produto>();
        private Dictionary<string, int> estoqueAtual = new Dictionary<string, int>();
        private Dictionary<string, decimal> valorAtual = new Dictionary<string, decimal>();

        // Método para popular o ComboBox com os nomes dos cafés
        private void PopularComboBoxCafes()
        {
            // Adiciona os nomes dos cafés ao ComboBox
            cbENTRADA.Items.Add("Café especial moído 250g");
            cbENTRADA.Items.Add("Café especial moído 1kg");
            cbENTRADA.Items.Add("Café especial em grãos 250g");
            cbENTRADA.Items.Add("Café especial em grãos 1kg");
            cbENTRADA.Items.Add("Café gourmet clássico 250g");
            cbENTRADA.Items.Add("Café gourmet clássico 1kg");
            cbENTRADA.Items.Add("Café gourmet intenso 1kg");
            // Define o primeiro item como selecionado por padrão
            if (cbENTRADA.Items.Count > 0)
            {
                cbENTRADA.SelectedIndex = 0;
            }
        }

        // Pré-carrega todos os produtos no estoque com quantidade e valor 0 para aparecerem na lista de ENTRADA
        private void InicializarEstoqueComProdutosZerados()
        {
            foreach (var item in cbENTRADA.Items)
            {
                var nome = item.ToString();
                if (!estoqueAtual.ContainsKey(nome))
                    estoqueAtual[nome] = 0;
                if (!valorAtual.ContainsKey(nome))
                    valorAtual[nome] = 0m;
            }

            AtualizarListView("ENTRADA");
        }

        // Método para gerar a grade (colunas) do ListView de produtos
        private void GerarGradeListViewProdutos()
        {
            // Define o modo de exibição do ListView para detalhes e data/hora
            lvPRODUTOS.View = View.Details;
            // Adiciona colunas ao ListView
            lvPRODUTOS.Columns.Add("Produto", 200); // Coluna para o nome do produto
            lvPRODUTOS.Columns.Add("Quantidade", 100); // Coluna para a quantidade
            lvPRODUTOS.Columns.Add("Valor", 100); // Coluna para o valor
            lvPRODUTOS.Columns.Add("Data/Hora", 150); // Coluna para a data e hora
            lvPRODUTOS.FullRowSelect = true; // Permite a seleção de toda a linha
            lvPRODUTOS.GridLines = true; // Exibe linhas de grade para melhor visualização
            lvPRODUTOS.MultiSelect = false; // Permite a seleção de apenas um item por vez
            lvPRODUTOS.HideSelection = false; // Mantém a seleção visível mesmo quando o ListView perde o foco
            lvPRODUTOS.Sorting = SortOrder.Ascending; // Ordena os itens em ordem crescente
            lvPRODUTOS.HeaderStyle = ColumnHeaderStyle.Clickable; // Permite clicar nos cabeçalhos das colunas para ordenar
            lvPRODUTOS.AllowColumnReorder = true; // Permite o reordenamento das colunas pelo usuário
            lvPRODUTOS.LabelEdit = false; // Desabilita a edição direta dos itens
            lvPRODUTOS.Scrollable = true; // Habilita a barra de rolagem se necessário
            lvPRODUTOS.BackColor = Color.White; // Define a cor de fundo do ListView
            lvPRODUTOS.ForeColor = Color.Black; // Define a cor do texto do ListView
            lvPRODUTOS.Font = new Font("Segoe UI", 10); // Define a fonte do texto do ListView



        }

        private void AtualizarListView(string tipo)
        {
            lvPRODUTOS.Items.Clear();
            if (tipo == "ENTRADA")
            {
                // Exibir estoque consolidado (produto, quantidade atual, valor atual)
                foreach (var kv in estoqueAtual.OrderBy(k => k.Key))
                {
                    var nome = kv.Key;
                    var qtd = kv.Value;
                    var val = valorAtual.ContainsKey(nome) ? valorAtual[nome] : 0m;
                    var item = new ListViewItem(nome);
                    item.SubItems.Add(qtd.ToString());
                    item.SubItems.Add(val.ToString("F2"));
                    // Não adiciona Data/Hora em ENTRADA
                    lvPRODUTOS.Items.Add(item);
                }
            }
            else if (tipo == "SAIDA")
            {
                lvPRODUTOS.Items.AddRange(listaSaidas.ToArray());
            }
        }


        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            lbProdutos.Text = "PRODUTOS ☕ :";
            //alterar visibilidade dos componentes
            labelValor.Visible = false; 
            numVALOR.Visible = false;
            btREMOVER.Visible = false;
            btATUALIZAR.Visible = false;
            lbQuantidade.Visible = true;
            numQUANT.Visible = true;
            btATUALIZAR.Visible = false;
            btLIMPAR.Visible = true;
            btADICIONAR.Visible = true;
            btSALVAR.Visible = true;
            lvPRODUTOS.Visible = true;
            lvENTRADAS.Visible = false;
            lvSAIDAS.Visible = false;
            btADICIONAR.Text = "ADICIONAR ✅";

            



            // ENTRADA: esconder Data/Hora e manter Valor visível
            if (lvPRODUTOS.Columns.Count > 3)
                lvPRODUTOS.Columns[3].Width = 0; // esconde Data/Hora
            if (lvPRODUTOS.Columns.Count > 2)
                lvPRODUTOS.Columns[2].Width = 100; // mantém Valor visível

            //ENTRADA: esconder valor da listview
            lvPRODUTOS.Columns[2].Width = 0;
            
            

            


            AtualizarListView("ENTRADA");
            cbENTRADA.SelectedIndex = -1;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbENTRADA_SelectedIndexChanged(object sender, EventArgs e)
        {
            //nao permitir a escrita
            cbENTRADA.DropDownStyle = ComboBoxStyle.DropDownList;

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void rbREMOVER_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btADICIONAR_Click(object sender, EventArgs e)
        {
            // Modo RELATÓRIO: usar como busca pelo produto na ComboBox
            if (rbRELATORIO.Checked)
            {
                string filtro = cbENTRADA.SelectedItem != null ? cbENTRADA.SelectedItem.ToString() : null;
                PreencherRelatorioEntradas(filtro);
                PreencherRelatorioSaidas(filtro);
                return;
            }

            if (cbENTRADA.SelectedItem == null)
            {
                MessageBox.Show("Por favor, selecione um produto.");
                return;
            }

            string produto = cbENTRADA.SelectedItem.ToString();
            int quantidade = (int)numQUANT.Value;
            decimal valor = rbSAIDA.Checked ? numVALOR.Value : 0;

            if (quantidade <= 0)
            {
                MessageBox.Show("A quantidade deve ser maior que zero.");
                return;
            }

            // 🔹 ENTRADA
            if (rbENTRADA.Checked)
            {
                Entrada entrada = new Entrada(produto, quantidade);
                historicoEntradas.Add(entrada);

                // Atualiza estoque
                if (estoqueAtual.ContainsKey(produto))
                    estoqueAtual[produto] += quantidade;
                else
                    estoqueAtual[produto] = quantidade;

                // Mantém o valor atual se já existir; não altera em ENTRADA
                if (!valorAtual.ContainsKey(produto))
                    valorAtual[produto] = 0m;

                // Histórico visual de entradas (consolidado não usa este item)
                var item = new ListViewItem(entrada.Nome);
                item.SubItems.Add(entrada.Quantidade.ToString());
                item.SubItems.Add(valorAtual[produto].ToString("F2"));
                listaEntradas.Add(item);

                AtualizarListView("ENTRADA");
            }

            // 🔹 SAÍDA
            else if (rbSAIDA.Checked)
            {
                // Verifica estoque
                if (!estoqueAtual.ContainsKey(produto))
                {
                    MessageBox.Show("Produto não existe no estoque!");
                    return;
                }
                if (estoqueAtual[produto] < quantidade)
                {
                    MessageBox.Show("Quantidade insuficiente no estoque!");
                    return;
                }

                // Atualiza estoque (desconta)
                estoqueAtual[produto] -= quantidade;

                // valor informado é unitário; armazenamos unitário no histórico
                Saida saida = new Saida(produto, quantidade, valor);
                historicoSaidas.Add(saida);

                // Atualiza o valor atual do produto para refletir o último valor unitário informado
                valorAtual[produto] = valor;

                // Adiciona no histórico visual de saídas mostrando o TOTAL (unitário x quantidade)
                decimal total = saida.Valor * saida.Quantidade;
                ListViewItem itemSaida = new ListViewItem(saida.Nome);
                itemSaida.SubItems.Add(saida.Quantidade.ToString());
                itemSaida.SubItems.Add(total.ToString("F2"));
                itemSaida.SubItems.Add(saida.DataHora.ToString("g"));
                listaSaidas.Add(itemSaida);

                // SAÍDA: garantir que Data/Hora esteja visível
                if (lvPRODUTOS.Columns.Count > 3)
                    lvPRODUTOS.Columns[3].Width = 150;
                if (lvPRODUTOS.Columns.Count > 2)
                    lvPRODUTOS.Columns[2].Width = 100;

                AtualizarListView("SAIDA");

                // 🔹 Resetar campos depois de adicionar
                cbENTRADA.SelectedIndex = -1;
                numQUANT.Value = 0;
                numVALOR.Value = 0;
            }
        }

        private void rbSAIDA_CheckedChanged(object sender, EventArgs e)
        {
            lbProdutos.Text = "PRODUTOS ☕ :";
            //alterar visibilidade dos componentes
            labelValor.Visible = true;
            numVALOR.Visible = true;
            btREMOVER.Visible = false;
            btATUALIZAR.Visible = false;
            labelValor.Visible = true;
            numVALOR.Visible = true;
            lbQuantidade.Visible = true;
            numQUANT.Visible = true;
            btATUALIZAR.Visible = false;
            btLIMPAR.Visible = true;
            btADICIONAR.Visible = true;
            btSALVAR.Visible = true;
            lvPRODUTOS.Visible = true;
            lvENTRADAS.Visible = false;
            lvSAIDAS.Visible = false;
            btADICIONAR.Text = "ADICIONAR ✅";

            btADICIONAR.FlatStyle = FlatStyle.Flat;
            btADICIONAR.FlatAppearance.BorderColor = Color.FromArgb(90, 160, 90); // contorno mais escuro
            btADICIONAR.FlatAppearance.BorderSize = 1;
            

            if (lvPRODUTOS.Columns.Count > 2)
                lvPRODUTOS.Columns[2].Width = 100; // Valor visível
            if (lvPRODUTOS.Columns.Count > 3)
                lvPRODUTOS.Columns[3].Width = 150; // Data/Hora visível

            AtualizarListView("SAIDA");
        }

        private void rbRELATORIO_CheckedChanged(object sender, EventArgs e)
        {
            //alterar nome de componentes
            lbProdutos.Text = "BUSCAR 🔎 :";
            btREMOVER.Visible = true;
            btATUALIZAR.Visible = true;
            //alterar visibilidade dos componentes apenas de RELATÓRIO
            labelValor.Visible = false;
            numVALOR.Visible = false;
            lbQuantidade.Visible = false;
            numQUANT.Visible = false;
            btATUALIZAR.Visible = false;
            btLIMPAR.Visible = false;
            btADICIONAR.Visible = true; // usar como Buscar
            btREMOVER.Visible = false;
            btSALVAR.Visible = false;
            lvPRODUTOS.Visible = false;
            lvENTRADAS.Visible = true;
            lvSAIDAS.Visible = true;
            btADICIONAR.Text = "BUSCAR 🔎";

            


            // Preenche relatórios completos
            PreencherRelatorioEntradas();
            PreencherRelatorioSaidas();
        }

        // RELATÓRIOS: Entradas (cópia de ENTRADA com total de produtos)
        private void PreencherRelatorioEntradas(string filtroNome = null)
        {
            lvENTRADAS.View = View.Details;
            if (lvENTRADAS.Columns.Count == 0)
            {
                lvENTRADAS.Columns.Add("Produto", 430);
                lvENTRADAS.Columns.Add("Quantidade", 60);
            }
            lvENTRADAS.Items.Clear();

            int totalQuantidade = 0;
            foreach (var kv in estoqueAtual.OrderBy(k => k.Key))
            {
                var nome = kv.Key;
                if (!string.IsNullOrEmpty(filtroNome) && !nome.Equals(filtroNome, StringComparison.OrdinalIgnoreCase))
                    continue;
                var qtd = kv.Value;
                var item = new ListViewItem(nome);
                item.SubItems.Add(qtd.ToString());
                lvENTRADAS.Items.Add(item);
                totalQuantidade += qtd;
            }

            var totalItem = new ListViewItem($"Total de produtos: {totalQuantidade}");
            lvENTRADAS.Items.Add(totalItem);

            //Deixar no modo detalhes(com colunas)
            lvENTRADAS.View = View.Details;

            // Mostrar grid (linhas de separação)
            lvENTRADAS.GridLines = true;

            // Mostrar cabeçalhos das colunas com estilo moderno
            lvENTRADAS.HeaderStyle = ColumnHeaderStyle.Nonclickable;

            // Seleção de linha inteira (não só a primeira célula)
            lvENTRADAS.FullRowSelect = true;

            // Desativar o estilo padrão do Windows para aplicar cores customizadas
            lvENTRADAS.OwnerDraw = false;

            // Cor de fundo da ListView (marrom claro)
            lvENTRADAS.BackColor = Color.FromArgb(210, 180, 140);

            // Cor do texto (recomendo um marrom escuro para contraste)
            lvENTRADAS.ForeColor = Color.FromArgb(60, 30, 10);

            // Cor ao selecionar item
            lvENTRADAS.HideSelection = false;
            lvENTRADAS.ForeColor = Color.Black;
            lvENTRADAS.SelectedItems.Clear();
            lvENTRADAS.FullRowSelect = true;
            lvENTRADAS.MultiSelect = false;
            lvENTRADAS.Activation = ItemActivation.OneClick;

            lvENTRADAS.Font = new Font("Segoe UI", 10, FontStyle.Regular);




        }

        // RELATÓRIOS: Saídas (usar histórico e exibir total por linha e total geral)
        private void PreencherRelatorioSaidas(string filtroNome = null)
        {
            lvSAIDAS.View = View.Details;
            if (lvSAIDAS.Columns.Count == 0)
            {
                lvSAIDAS.Columns.Add("Produto", 200);
                lvSAIDAS.Columns.Add("Quantidade", 100);
                lvSAIDAS.Columns.Add("Valor", 100); // exibirá TOTAL
                lvSAIDAS.Columns.Add("Data/Hora", 150);
            }
            lvSAIDAS.Items.Clear();

            decimal totalVendido = 0m;
            foreach (var s in historicoSaidas)
            {
                if (!string.IsNullOrEmpty(filtroNome) && !s.Nome.Equals(filtroNome, StringComparison.OrdinalIgnoreCase))
                    continue;

                decimal total = s.Valor * s.Quantidade; // Valor unitário x qtd
                var item = new ListViewItem(s.Nome);
                item.SubItems.Add(s.Quantidade.ToString());
                item.SubItems.Add(total.ToString("F2"));
                item.SubItems.Add(s.DataHora.ToString("g"));
                lvSAIDAS.Items.Add(item);
                totalVendido += total;
            }

            var totalItem = new ListViewItem($"Total do valor vendido: {totalVendido:F2}");
            lvSAIDAS.Items.Add(totalItem);

            //Deixar no modo detalhes(com colunas)
            lvSAIDAS.View = View.Details;

            // Mostrar grid (linhas de separação)
            lvSAIDAS.GridLines = true;

            // Mostrar cabeçalhos das colunas com estilo moderno
            lvSAIDAS.HeaderStyle = ColumnHeaderStyle.Nonclickable;

            // Seleção de linha inteira (não só a primeira célula)
            lvSAIDAS.FullRowSelect = true;

            // Desativar o estilo padrão do Windows para aplicar cores customizadas
            lvSAIDAS.OwnerDraw = false;

            // Cor de fundo da ListView (marrom claro)
            lvSAIDAS.BackColor = Color.FromArgb(210, 180, 140);

            // Cor do texto (recomendo um marrom escuro para contraste)
            lvSAIDAS.ForeColor = Color.FromArgb(60, 30, 10);

            // Cor ao selecionar item
            lvSAIDAS.HideSelection = false;
            lvSAIDAS.ForeColor = Color.Black;
            lvSAIDAS.SelectedItems.Clear();
            lvSAIDAS.FullRowSelect = true;
            lvSAIDAS.MultiSelect = false;
            lvSAIDAS.Activation = ItemActivation.OneClick;

            lvSAIDAS.Font = new Font("Segoe UI", 10, FontStyle.Regular);


        }

        private void numQUANT_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numVALOR_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btLIMPAR_Click(object sender, EventArgs e)
        {
            // Limpar conforme a aba/ação selecionada
            if (rbENTRADA.Checked)
            {
                // Zera as quantidades do estoque atual e atualiza a listagem de ENTRADA
                var chaves = estoqueAtual.Keys.ToList();
                foreach (var key in chaves)
                {
                    estoqueAtual[key] = 0;
                }
                AtualizarListView("ENTRADA");

                // Persiste a limpeza no banco
                try
                {
                    PostgresRepository.SaveAll(estoqueAtual, valorAtual, historicoEntradas, historicoSaidas);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Falha ao salvar a limpeza no banco: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (rbSAIDA.Checked)
            {
                // Limpa o histórico de saídas exibido
                listaSaidas.Clear();
                historicoSaidas.Clear();
                AtualizarListView("SAIDA");

                // Persiste a limpeza no banco
                try
                {
                    PostgresRepository.SaveAll(estoqueAtual, valorAtual, historicoEntradas, historicoSaidas);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Falha ao salvar a limpeza no banco: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btSALVAR_Click(object sender, EventArgs e)
        {
            try
            {
                PostgresRepository.SaveAll(estoqueAtual, valorAtual, historicoEntradas, historicoSaidas);
                MessageBox.Show("Dados salvos com sucesso no PostgreSQL (EosForms).", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Falha ao salvar no PostgreSQL: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btATUALIZAR_Click(object sender, EventArgs e)
        {
            // Recarrega do banco e atualiza a interface
            try
            {
                PostgresRepository.LoadAll(out var est, out var val, out var histEnt, out var histSai);
                estoqueAtual = est;
                valorAtual = val;
                historicoEntradas = histEnt;
                historicoSaidas = histSai;

                // Reconstrói lista de saídas
                listaSaidas.Clear();
                foreach (var s in historicoSaidas)
                {
                    var itemSaida = new ListViewItem(s.Nome);
                    itemSaida.SubItems.Add(s.Quantidade.ToString());
                    itemSaida.SubItems.Add(s.Valor.ToString("F2"));
                    itemSaida.SubItems.Add(s.DataHora.ToString("g"));
                    listaSaidas.Add(itemSaida);
                }

                AtualizarListView("ENTRADA");
                MessageBox.Show("Dados recarregados do banco com sucesso.", "Atualizar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Falha ao recarregar: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lvPRODUTOS_SelectedIndexChanged(object sender, EventArgs e)
        {

            // Cor de fundo da ListView (marrom claro)
            lvPRODUTOS.BackColor = Color.FromArgb(210, 180, 140);

            // Cor do texto (recomendo um marrom escuro para contraste)
            lvPRODUTOS.ForeColor = Color.FromArgb(60, 30, 10);

        }

        private void btSAIR_Click(object sender, EventArgs e)
        {
            this.Close(); // fecha o formulário atual
        }

        private void btATUALIZAR_Click_1(object sender, EventArgs e)
        {

        }

        private void lbProdutos_Click(object sender, EventArgs e)
        {

        }

        private void lvENTRADAS_SelectedIndexChanged(object sender, EventArgs e)
        {
            lvENTRADAS.BackColor = Color.FromArgb(210, 180, 140);

            // Cor do texto (recomendo um marrom escuro para contraste)
            lvENTRADAS.ForeColor = Color.FromArgb(60, 30, 10);
        }

        private void lvSAIDAS_SelectedIndexChanged(object sender, EventArgs e)
        {
            lvSAIDAS.BackColor = Color.FromArgb(210, 180, 140);

            // Cor do texto (recomendo um marrom escuro para contraste)
            lvSAIDAS.ForeColor = Color.FromArgb(60, 30, 10);
        }
    }
}
