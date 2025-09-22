using DynamicForm.Context;
using DynamicForm.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace DynamicForm.Controllers
{
    public class FormController : Controller
    {
        private readonly ApplicationDbContext _context;
        public FormController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Dinamik form tasarım ekranını gösterir.
        public async Task<IActionResult> CreateDesigner(int? formId)
        {
            Entities.DynamicForm model;
            if (formId.HasValue)
            {
                // İlgili formu ve alanlarını veritabanından çekiyoruz
                model = await _context.DynamicForms
                .Include(f => f.Fields)
                                       .FirstOrDefaultAsync(f => f.Id == formId.Value);
                if (model == null)
                {
                    return NotFound();
                }
            }
            else
            {
                // Yeni form oluşturulacaksa boş bir model
                model = new Entities.DynamicForm();
            }
            return View(model);
        }

        // Ajax ile gönderilen dinamik form verisini veritabanına kaydeder.
        [HttpPost]
        public async Task<IActionResult> CreateForm([FromForm]string form, List<IFormFile> Files)
        {
            if (string.IsNullOrEmpty(form))
                return BadRequest("Form verisi alınamadı.");

            var formModel = JsonConvert.DeserializeObject<Entities.DynamicForm>(form);


            // Dosyaları kaydetme işlemi
            if (Files != null && Files.Any())
            {
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                Directory.CreateDirectory(uploadPath);
                int index = 0;
                foreach (var file in Files)
                {
                    if (file.Length == 0) // Boş dosya kontrolü
                    {
                        Console.WriteLine($"Boş dosya alındı: {file.FileName}");
                    }
                    else
                    {
                        var filePath = Path.Combine(uploadPath, file.FileName);
                        // Eğer dosya zaten varsa, önce sil
                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                        }
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                            formModel.Fields[index].ImageUrl = "/uploads/"+file.FileName;
                        }
                    }
                    index++;
                }
            }
            if (formModel.Id > 0)
            {
                var dynamicForm =await _context.DynamicForms.FirstOrDefaultAsync(x => x.Id == formModel.Id);
                if (dynamicForm is not null) {
                    dynamicForm.Title = formModel.Title;
                }
                var formFields = await _context.FormFields.Where(x => x.DynamicFormId == formModel.Id).ToListAsync();
                _context.FormFields.RemoveRange(formFields);
                formModel.Fields.ForEach(x => x.DynamicFormId = formModel.Id);
                await _context.FormFields.AddRangeAsync(formModel.Fields);
            }
            else
            {
                _context.DynamicForms.Add(formModel);
            }

        
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                throw;
            }


            // Oluşturulan formun Id'sini döndürüyoruz.
            return Ok(formModel.Id);
        }


        // Oluşturulan formları listeleyen action
        public async Task<IActionResult> ListForms()
        {
            var forms = await _context.DynamicForms.OrderByDescending(f => f.Id).ToListAsync();
            return View(forms);
        }

        // Kullanıcıya formu doldurma ekranını gösterir.
        // Örneğin: /Form/FillForm/5 şeklinde form id gönderilir.
        public async Task<IActionResult> FillForm(int id)
        {
            var form = await _context.DynamicForms
                .Include(f => f.Fields)
                .FirstOrDefaultAsync(f => f.Id == id);
            if (form == null)
                return NotFound();

            return View(form);
        }


        // Kullanıcının doldurduğu formu alıp veritabanına kaydeder.
        [HttpPost]
        public async Task<IActionResult> SubmitForm(IFormCollection formCollection)
        {
            int formId = int.Parse(formCollection["DynamicFormId"]);
            var data = new Dictionary<string, string>();

            // Dinamik olarak gönderilen tüm alan verilerini toplayın.
            foreach (var key in formCollection.Keys)
            {
                if (key != "DynamicFormId")
                {
                    data[key] = formCollection[key];
                }
            }

            var submission = new FormSubmission
            {
                DynamicFormId = formId,
                SubmissionData = JsonConvert.SerializeObject(data),
                SubmittedAt = DateTime.Now
            };

            _context.FormSubmissions.Add(submission);
            await _context.SaveChangesAsync();

            return RedirectToAction("SubmissionSuccess");
        }


        public IActionResult SubmissionSuccess()
        {
            return View();
        }


        // Form gönderimlerini listeleme
        public async Task<IActionResult> ListSubmissions()
        {
            var submissions = await _context.FormSubmissions
                                            .OrderByDescending(s => s.SubmittedAt)
                                            .ToListAsync();
            return View(submissions);
        }
    }

}
