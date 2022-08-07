using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.Reporting.WebForms;

namespace latihan2.Controllers
{
    public class ReportsController : Controller
    {
        // GET: Reports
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

        public ActionResult namaklien2(string namaklien2)
        {
            string ssrsUrl = ConfigurationManager.AppSettings["SSRSReportsUrl"].ToString();
            ReportViewer viewer = new ReportViewer();
            viewer.ProcessingMode = ProcessingMode.Remote;
            viewer.SizeToReportContent = true;
            viewer.AsyncRendering = true;
            viewer.ServerReport.ReportServerUrl = new Uri(ssrsUrl);
            viewer.ServerReport.ReportPath = "/latihan3";

            if (namaklien2 != null)
            {
                ReportParameter param = new ReportParameter();
                param.Name = "namaklien2";
                param.Values.Add(namaklien2);

                viewer.ServerReport.SetParameters(param);
            }
            ViewBag.ReportViewer = viewer;
            return View("Index");
        }


    }
}