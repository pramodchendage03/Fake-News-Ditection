using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Fake_new_Detection.Pages
{
    public class SubmitNewsModel : PageModel
    {
        private readonly IConfiguration _config;

        public SubmitNewsModel(IConfiguration config)
        {
            _config = config;
        }

        [BindProperty]
        public string Title { get; set; }

        [BindProperty]
        public string Content { get; set; }

        public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }

        public IActionResult OnPost()
        {
            try
            {
                string connStr = _config.GetConnectionString("DefaultConnection");

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    string query =
                        "INSERT INTO Newstext (Title, Content) VALUES (@Title, @Content)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Title", Title);
                    cmd.Parameters.AddWithValue("@Content", Content);

                    cmd.ExecuteNonQuery();

                    SuccessMessage = "News submitted successfully!";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }

            return Page();
        }
    }
}
