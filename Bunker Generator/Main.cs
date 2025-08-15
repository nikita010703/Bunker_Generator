using System;
using System.Reflection;

namespace Bunker_Generator {
    public partial class Main : Form {
        string cataclysm;
        Generator gen;
        List<Label> labels;
        List<List<string>> players;

        public Main() {
            InitializeComponent();
            gen = new Generator();
            cataclysm = gen.getRandomCataclysm();
            labels = new List<Label>() { lbl0, lbl1, lbl2, lbl3, lbl4, lbl5, lbl6, lbl7 };
            players= new List<List<string>>();
        }

        private void btnAddNewPlayer_Click(object sender, EventArgs e) {
            lBoxPlayers.Items.Add(txtNewPlayer.Text);
            List<string> person = gen.getRandomPersonality();
            players.Add(person);
            for (int i = 0; i < person.Count; i++) {
                labels[i].Text = person[i];
            }
        }

        private void lBoxPlayers_SelectedIndexChanged(object sender, EventArgs e) {
            if (lBoxPlayers.SelectedIndex > players.Count || lBoxPlayers.SelectedIndex == -1)
                return;

            for (int i = 0; i < players[lBoxPlayers.SelectedIndex].Count; i++) {
                labels[i].Text = players[lBoxPlayers.SelectedIndex][i];
            }
        }

        private void btnHide_Click(object sender, EventArgs e) {
            pnlHide.Visible = true;
        }

        private void btnShow_Click(object sender, EventArgs e) {
            pnlHide.Visible = false;
        }

        private void btnGenerateCataclysm_Click(object sender, EventArgs e) {
            cataclysm = gen.getRandomCataclysm();
        }

        private void btnShowCataclysm_Click(object sender, EventArgs e) {
            MessageBox.Show(cataclysm, "Ваш катаклизм:");
        }
    }
}