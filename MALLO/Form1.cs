using System;
using System.Drawing;
using System.Windows.Forms;

namespace MALLO
{
    public partial class Form1 : Form
    {
        private TextBox txtBudget;
        private TextBox txtCost;
        private ComboBox cmbUrgency;
        private NumericUpDown nudImportance;
        private ComboBox cmbRisk;
        private Button btnEvaluate;
        private Button btnReset;
        private Label lblResults;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            Text = "MALLO_IT201WM_LABACT3CDBS_MIDTERM";
            Size = new Size(650, 420);
            StartPosition = FormStartPosition.CenterScreen;

            var lblBudget = new Label() { Text = "Budget:", Left = 20, Top = 20, Width = 120 };
            txtBudget = new TextBox() { Left = 150, Top = 18, Width = 150 };

            var lblCost = new Label() { Text = "Estimated Cost:", Left = 20, Top = 60, Width = 120 };
            txtCost = new TextBox() { Left = 150, Top = 58, Width = 150 };

            var lblUrgency = new Label() { Text = "Urgency Level:", Left = 20, Top = 100, Width = 120 };
            cmbUrgency = new ComboBox() { Left = 150, Top = 98, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbUrgency.Items.AddRange(new[] { "Low", "Medium", "High" });
            cmbUrgency.SelectedIndex = 1;

            var lblImportance = new Label() { Text = "Importance (1-10):", Left = 20, Top = 140, Width = 120 };
            nudImportance = new NumericUpDown() { Left = 150, Top = 138, Width = 70, Minimum = 1, Maximum = 10, Value = 5 };

            var lblRisk = new Label() { Text = "Risk Level:", Left = 20, Top = 180, Width = 120 };
            cmbRisk = new ComboBox() { Left = 150, Top = 178, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRisk.Items.AddRange(new[] { "Low", "Medium", "High" });
            cmbRisk.SelectedIndex = 1;

            btnEvaluate = new Button() { Text = "Evaluate", Left = 150, Top = 220, Width = 100 };
            btnReset = new Button() { Text = "Reset", Left = 260, Top = 220, Width = 100 };

            lblResults = new Label() { Left = 20, Top = 260, Width = 600, Height = 100, BorderStyle = BorderStyle.FixedSingle };

            Controls.AddRange(new Control[] {
                lblBudget, txtBudget, lblCost, txtCost, lblUrgency, cmbUrgency,
                lblImportance, nudImportance, lblRisk, cmbRisk, btnEvaluate, btnReset, lblResults
            });

            btnEvaluate.Click += (s, e) => OnEvaluate();
            btnReset.Click += (s, e) => ResetForm();
        }
        private bool IsEmpty(string input) => string.IsNullOrWhiteSpace(input);

        private bool IsNumeric(string input, out double value) => double.TryParse(input, out value);

        private string CheckAffordability(double budget, double cost)
        {
            if (budget <= 0) return "Critical";
            if (cost <= budget) return "Affordable";
            if (cost <= budget * 1.2) return "Not Affordable";
            return "Critical";
        }

        private int ComputePriority(int importance, string urgency)
        {
            int weight = 1;
            switch (urgency)
            {
                case "Low":
                    weight = 1;
                    break;
                case "Medium":
                    weight = 2;
                    break;
                case "High":
                    weight = 3;
                    break;
                default:
                    weight = 1;
                    break;
            }

            return importance * weight;
        }

        private string EvaluateRisk(string riskLevel)
        {
            if (string.Equals(riskLevel, "Low", StringComparison.OrdinalIgnoreCase))
                return "Safe";
            if (string.Equals(riskLevel, "High", StringComparison.OrdinalIgnoreCase))
                return "High Risk";
            // default and Medium
            return "Moderate";
        }

        private string GenerateDecision(string affordability, int priorityScore, string risk)
        {
            if (affordability == "Affordable" && risk == "Safe" && priorityScore >= 15)
                return "Proceed Immediately";
            if (affordability == "Affordable" && priorityScore >= 10)
                return "Proceed with Caution";
            if (affordability == "Not Affordable" && priorityScore >= 20 && risk != "High Risk")
                return "Proceed with Caution";
            if (affordability == "Critical")
                return "Not Recommended";
            return "Delay Decision";
        }

        private string GenerateExplanation(string affordability, int priorityScore, string risk, string decision)
        {
            string expl = string.Format("Affordability is {0}. Priority score is {1}. Risk assessed as {2}. ", affordability, priorityScore, risk);
            if (decision == "Proceed Immediately")
                return expl + "Conditions are favorable; budget supports the decision and priority is high.";
            if (decision == "Proceed with Caution")
                return expl + "Some concerns exist (budget/risk/priority). Consider mitigation or partial steps.";
            if (decision == "Delay Decision")
                return expl + "Not enough justification now. Re-evaluate or reduce cost/increase budget.";
            if (decision == "Not Recommended")
                return expl + "Cost or risk is too high relative to benefits; avoid proceeding.";
            return expl + "Decision recommends further review.";
        }

        private void DisplayResult(string affordability, int priorityScore, string risk, string decision, string explanation)
        {
            lblResults.Text = $"Affordability: {affordability}\n" +
                              $"Priority Score: {priorityScore}\n" +
                              $"Risk Level: {risk}\n" +
                              $"Final Decision: {decision}\n\n" +
                              $"Explanation:\n{explanation}";
        }

        private void ResetForm()
        {
            txtBudget.Text = "";
            txtCost.Text = "";
            cmbUrgency.SelectedIndex = 1;
            nudImportance.Value = 5;
            cmbRisk.SelectedIndex = 1;
            lblResults.Text = "";
        }

        private void OnEvaluate()
        {
            if (IsEmpty(txtBudget.Text) || IsEmpty(txtCost.Text))
            {
                MessageBox.Show("Please enter both Budget and Estimated Cost.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsNumeric(txtBudget.Text, out double budget) || !IsNumeric(txtCost.Text, out double cost))
            {
                MessageBox.Show("Budget and Estimated Cost must be numeric.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Compute modules
            string affordability = CheckAffordability(budget, cost);
            int priorityScore = ComputePriority((int)nudImportance.Value, cmbUrgency.SelectedItem?.ToString() ?? "Medium");
            string risk = EvaluateRisk(cmbRisk.SelectedItem?.ToString() ?? "Medium");
            string decision = GenerateDecision(affordability, priorityScore, risk);
            string explanation = GenerateExplanation(affordability, priorityScore, risk, decision);

            // Display
            DisplayResult(affordability, priorityScore, risk, decision, explanation);
        }
    }
}
