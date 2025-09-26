using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Windows.Forms;

namespace ZodiacUI
{
    public partial class Form1 : Form
    {
        private object selectedSign;

        public Form1()
        {
            InitializeComponent();


        }

        public void btnLoadSigns_Click(object sender, EventArgs e)
        {
            try
            {
                HttpClient client = new HttpClient();


                var response = client.GetAsync("https://localhost:7207/api/Zodiac/Signs").Result;

                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result;

                    var zodiacList = JsonConvert.DeserializeObject<List<ZodiacSignSummary>>(json);
                    zodiacList.Insert(0, new ZodiacSignSummary
                    {
                        Id = 0,
                        Name = "----Select One---"
                    });
                    cmbZodiacs.DataSource = zodiacList;
                    cmbZodiacs.DisplayMember = "Name";
                    cmbZodiacs.ValueMember = "Id";
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load Zodiac signs. Make sure the API is running.\nError: " + ex.Message);
            }
        }



        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void cmbZodiacs_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cmbZodiacs.SelectedItem is ZodiacSignSummary selected)
            {
                txtDetails.Clear();
                tbp.Clear();
                int selectedId = selected.Id;



                txtDetails.Text = "Loading details...";

                HttpClient client = new HttpClient();
                var response = client.GetAsync($"https://localhost:7207/api/Zodiac/{selectedId}").Result;

                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result;
                    var zodiacDetail = JsonConvert.DeserializeObject<ZodiacDetail>(json);


                    txtDetails.Text = $"Name: {zodiacDetail.Name} ({zodiacDetail.MyanmarMonth})\r\n" +
                                      $"Dates: {zodiacDetail.Dates}\r\n" +
                                      $"Element: {zodiacDetail.Element}\r\n\r\n" +
                                      $"Character:\r\n{zodiacDetail.Character}";
                    tbp.AppendText($"Loyal: {zodiacDetail.Loyal}\r\n");
                    tbp.AppendText($"Angry: {zodiacDetail.Angry}\r\n\r\n");

                    if (zodiacDetail.Traits != null && zodiacDetail.Traits.Count > 0)
                    {
                        tbp.AppendText("Traits:\r\n");
                        foreach (var trait in zodiacDetail.Traits)
                        {
                            tbp.AppendText($"  • {trait.Name}: {trait.Percentage}%\r\n");
                        }
                    }

                }

                if(cmbZodiacs.ValueMember is null)
                {
                    MessageBox.Show("API returned an error: " + response.StatusCode);
                }
            }
        }

        private void tbp_TextChanged(object sender, EventArgs e)
        {

        }
    }




}
