using Sem7;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sem8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
        }
        Animal animal;
        private void Form1_Load(object sender, EventArgs e)
        {
            Species_list.Items.Add("Platypus");
            Species_list.Items.Add("Tasmanian Devil");
            Species_list.Items.Add("Human");
            Profession_list.Items.Add("Hobo");
            Profession_list.Items.Add("Office clerc");
            Profession_list.Items.Add("Manager");
        }

        private void Species_list_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Species_list.SelectedItem.ToString() == "Human") { Profession_list.Visible = true; SalaryBox.Visible = true; MassBox.Text = "Дата найма"; }
            else { Profession_list.Visible = false; Profession_list.SelectedItem = null; SalaryBox.Visible = false; MassBox.Text = "Масса"; }
        }

        private void Createb_Click(object sender, EventArgs e)
        {if (NameBox.Text != "" && MassBox.Text != "")
            {
                switch (Species_list.SelectedItem.ToString())
                {
                    case "Platypus":
                        animal = new Platypus(NameBox.Text,Convert.ToDouble(MassBox.Text));
                        Animal_list.Items.Add(animal);
                        break;
                    case "Tasmanian Devil":
                        animal = new Tasmanian_Devil(NameBox.Text, Convert.ToDouble(MassBox.Text));
                        Animal_list.Items.Add(animal);
                        break;
                    case "Human":
                        switch (Profession_list.SelectedItem) 
                        {
                            case "Office clerc":
                                animal = new RegularEmployee(NameBox.Text, Convert.ToDateTime(MassBox.Text), Convert.ToDouble(SalaryBox.Text));
                                Animal_list.Items.Add(animal);
                                break;
                            case "Manager":
                                animal = new Manager(NameBox.Text, Convert.ToDateTime(MassBox.Text), Convert.ToDouble(SalaryBox.Text));
                                Animal_list.Items.Add(animal);
                                break;
                            default:
                                animal = new Human(NameBox.Text);
                                Animal_list.Items.Add(animal);
                                break;
                            case null:
                                animal = new Human(NameBox.Text);
                                Animal_list.Items.Add(animal);
                                break;
                        }
                        break;
                }
            }
        }
    }
}
