using Microsoft.Reporting.WebForms;
using System;
using System.Configuration;
using System.Web.Mvc;

namespace latihan2.Controllers
{
    public class ReportsController : Controller
    {
        public ActionResult Index()
        {
            string ssrsUrl = ConfigurationManager.AppSettings["SSRSReportsUrl"].ToString();
            ReportViewer viewer = new ReportViewer();
            viewer.ProcessingMode = ProcessingMode.Remote;
            viewer.SizeToReportContent = true;
            viewer.AsyncRendering = true;
            viewer.ServerReport.ReportServerUrl = new Uri(ssrsUrl);
            viewer.ServerReport.ReportPath = "/latihan2";
            ViewBag.ReportViewer = viewer;
            return View();
        }

        [HttpPost]
        public ActionResult namaklien(string namaklien)
        {
            string ssrsUrl = ConfigurationManager.AppSettings["SSRSReportsUrl"].ToString();
            ReportViewer viewer = new ReportViewer();
            viewer.ProcessingMode = ProcessingMode.Remote;
            viewer.SizeToReportContent = true;
            viewer.AsyncRendering = true;
            viewer.ServerReport.ReportServerUrl = new Uri(ssrsUrl);
            viewer.ServerReport.ReportPath = "/latihan1";

            if (namaklien != null)
            {
                ReportParameter param = new ReportParameter();
                param.Name = "namaklien";
                param.Values.Add(namaklien);

                viewer.ServerReport.SetParameters(param);
            }
            ViewBag.ReportViewer = viewer;
            return View("Index");
        }
    }
}