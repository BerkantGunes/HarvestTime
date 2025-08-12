using Agriculture.Models;
using ClosedXML.Excel;
using DataAccessLayer.Contexts;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;

namespace Agriculture.Controllers
{
    public class ReportController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult StaticReport()
        {
            ExcelPackage excelPackage = new ExcelPackage();
            var workbook = excelPackage.Workbook.Worksheets.Add("File1");

            workbook.Cells[1, 1].Value = "ProductName";
            workbook.Cells[1, 2].Value = "Product Category";
            workbook.Cells[1, 3].Value = "Product Stock";

            workbook.Cells[2, 1].Value = "Lentil";
            workbook.Cells[2, 2].Value = "Legumes";
            workbook.Cells[2, 3].Value = "1280 kg";

            workbook.Cells[3, 1].Value = "Wheat";
            workbook.Cells[3, 2].Value = "Legumes";
            workbook.Cells[3, 3].Value = "2860 kg";

            workbook.Cells[4, 1].Value = "Barley";
            workbook.Cells[4, 2].Value = "Legumes";
            workbook.Cells[4, 3].Value = "2340 kg";

            workbook.Cells[5, 1].Value = "Tea";
            workbook.Cells[5, 2].Value = "Legumes";
            workbook.Cells[5, 3].Value = "1960 kg";

            var bytes = excelPackage.GetAsByteArray();
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "StaticReport.xlsx");
        }
        public List<ContactModel> ContactList()
        {
            List<ContactModel> contactModels = new List<ContactModel>();
            using (var context=new AgricultureContext())
            {
                contactModels = context.Contacts.Select(x => new ContactModel
                {
                    ContactId = x.ContactId,
                    ContactName = x.Name,
                    ContactDate = x.Date,
                    ContactMail = x.Mail,
                    ContactMessage = x.Message
                }).ToList();
            }
            return contactModels;
        }
        public IActionResult ContactReport()
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Message List");
                worksheet.Cell(1, 1).Value = "Message Id";
                worksheet.Cell(1, 2).Value = "Message Sender";
                worksheet.Cell(1, 3).Value = "Mail Address";
                worksheet.Cell(1, 4).Value = "Message Context";
                worksheet.Cell(1, 5).Value = "Message Date";

                int contactRowCount = 2;
                foreach(var item in ContactList())
                {
                    worksheet.Cell(contactRowCount, 1).Value = item.ContactId;
                    worksheet.Cell(contactRowCount, 2).Value = item.ContactName;
                    worksheet.Cell(contactRowCount, 3).Value = item.ContactMail;
                    worksheet.Cell(contactRowCount, 4).Value = item.ContactMessage;
                    worksheet.Cell(contactRowCount, 5).Value = item.ContactDate;
                    contactRowCount++; //3 ve sonraki satırlara gecer döngü bittikce
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheet.sheet", "MessageReport.xlsx");
                }
            }
        }
        public List<AnnouncementModel> AnnouncementList()
        {
            List<AnnouncementModel> announcementModels = new List<AnnouncementModel>();
            using (var context = new AgricultureContext())
            {
                announcementModels = context.Announcements.Select(x => new AnnouncementModel
                {
                    Id = x.AnnouncementId,
                    Title = x.Title,
                    Description = x.Description,
                    Date = x.Date,
                    Status = x.Status
                }).ToList();
            }
            return announcementModels;
        }
        public IActionResult AnnouncementReport()
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Announcement List");
                worksheet.Cell(1, 1).Value = "Announcement Id";
                worksheet.Cell(1, 2).Value = "Title";
                worksheet.Cell(1, 3).Value = "Description";
                worksheet.Cell(1, 4).Value = "Date";
                worksheet.Cell(1, 5).Value = "Status";

                int contactRowCount = 2;
                foreach (var item in AnnouncementList())
                {
                    worksheet.Cell(contactRowCount, 1).Value = item.Id;
                    worksheet.Cell(contactRowCount, 2).Value = item.Title;
                    worksheet.Cell(contactRowCount, 3).Value = item.Description;
                    worksheet.Cell(contactRowCount, 4).Value = item.Date;
                    worksheet.Cell(contactRowCount, 5).Value = item.Status;
                    contactRowCount++; //3 ve sonraki satırlara gecer döngü bittikce
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheet.sheet", "AnnouncementReport.xlsx");
                }
            }
        }
    }
}
