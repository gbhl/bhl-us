using System.Configuration;
using System.Web.Mvc;
using System.Web.Routing;

namespace MOBOT.BHL.Web2
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute("Contact-Legacy", "feedback.aspx", new { controller = "Contact", action = "Index" });
            routes.MapRoute("Contact", "contact", new { controller = "Contact", action = "Index" });

            routes.MapRoute("PermissionsRedirect", "permissions", new { controller = "Redirect", action = "Permissions" });
            routes.MapRoute("AboutRedirect", "about", new { controller = "Redirect", action = "About" });

            routes.MapRoute("OpenUrl", "openurl", new { controller = "OpenUrl", action = "OpenUrlResolver" });
            routes.MapRoute("OpenUrl-Help-aspx", "openurlhelp.aspx", new { controller = "OpenUrl", action = "Help" });
            routes.MapRoute("OpenUrl-Help-Legacy", "openurlhelp", new { controller = "OpenUrl", action = "Help" });
            routes.MapRoute("OpenUrl-Help", "openurl/help", new { controller = "OpenUrl", action = "Help" });
            routes.MapRoute("OpenUrl-None-aspx", "openurlnone.aspx", new { controller = "OpenUrl", action = "None" });
            routes.MapRoute("OpenUrl-None-Legacy", "openurlnone", new { controller = "OpenUrl", action = "None" });
            routes.MapRoute("OpenUrl-None", "openurl/none", new { controller = "OpenUrl", action = "None" });
            routes.MapRoute("OpenUrl-Multiple-aspx", "openurlmultiple.aspx", new { controller = "OpenUrl", action = "Multiple" });
            routes.MapRoute("OpenUrl-Multiple-Legacy", "openurlmultiple", new { controller = "OpenUrl", action = "Multiple" });
            routes.MapRoute("OpenUrl-Multiple", "openurl/multiple", new { controller = "OpenUrl", action = "Multiple" });

            routes.MapRoute("DarwinLibraryConcepts-Legacy", "dlconcepts.aspx", new { controller = "DL", action = "Concepts" });
            routes.MapRoute("DarwinLibraryConcepts", "dl/concepts", new { controller = "DL", action = "Concepts" });
            routes.MapRoute("DarwinLibraryIndexBrowse-Legacy", "dlindexbrowse.aspx", new { controller = "DL", action = "IndexBrowse" });
            routes.MapRoute("DarwinLibraryIndexBrowse", "dl/indexbrowse", new { controller = "DL", action = "IndexBrowse" });

            routes.MapRoute("API3", "api3", new { controller = "Api", action = "Api3Handler" });
            routes.MapRoute("API2-http", "api2/httpQuery.ashx", new { controller = "Api", action = "Api2Handler" });
            routes.MapRoute("API2", "api2", new { controller = "Api", action = "Api2Handler" });
            routes.MapRoute("ApiGetKey-Legacy", "GetApiKey.aspx", new { controller = "Api", action = "GetKey" });
            routes.MapRoute("ApiGetKey", "api/getkey", new { controller = "Api", action = "GetKey" });

            routes.MapRoute("OAI", "oai", new { controller = "Service", action = "OAIResolver" });
            routes.MapRoute("GeneratePdf", "generatepdf", new { controller = "Service", action = "GeneratePDF" });
            routes.MapRoute("PageSummary", "pagesummary", new { controller = "Service", action = "PageSummary" });

            routes.MapRoute("ServiceDefault", "service/{action}", new { controller = "Service" });

            routes.MapRoute("Search", "search", new { controller = "Search", action = "Index" });
            routes.MapRoute("SearchPage", "search/pages", new { controller = "Search", action = "Pages" });

            routes.MapRoute("Advanced-Search-Tab", "advsearch/{searchtype}",
                new { controller = "Search", action = "Advanced" },
                new RouteValueDictionary { { "searchtype", "book" } });
            routes.MapRoute("Advanced-Search", "advsearch", new { controller = "Search", action = "Advanced" });

            routes.MapRoute("BrowseTitles", "browse/titles/{start}/{sort}", new { controller = "Browse", action = "Titles", start = "a", sort="title" });
            routes.MapRoute("BrowseAuthors", "browse/authors/{start}", new { controller = "Browse", action = "Authors", start = "a" });
            routes.MapRoute("BrowseYear", "browse/year/{start}/{end}/{sort}", new { controller = "Browse", action = "Year", start = 1450, end = 1580, sort = "title" });
            routes.MapRoute("BrowseCollections", "browse/collections", new { controller = "Browse", action = "Collections" });
            routes.MapRoute("BrowseCollection", "browse/collection/{id}/{start}/{sort}", new { controller = "Browse", action = "Collection", start = "all", sort = "title" });
            routes.MapRoute("BrowseContributors", "browse/contributors", new { controller = "Browse", action = "Contributors" });
            routes.MapRoute("BrowseContributor", "browse/contributor/{id}/{start}/{sort}", new { controller = "Browse", action = "Contributor", start = "all", sort = "title" });

            routes.MapRoute("Collection-details", "collection/{collectionid}", new { controller = "Collection", action = "Index" });

            routes.MapRoute("Name", "name/{name}", new { controller = "Name", action = "Index" });
            routes.MapRoute("NameList", "namelist", new { controller = "Name", action = "NameList" });
            routes.MapRoute("NameListDownload", "namelistdownload", new { controller = "Name", action = "NameListDownload" });
            routes.MapRoute("NameDetail", "namedetail/{name}", new { controller = "NameDetail", action = "Index" });

            routes.MapRoute("IA", "ia/{id}", new { controller = "Item", action = "Index", idtype = "ia" });

            if (ConfigurationManager.AppSettings["IIIFState"] == "off") // IIIF disabled
            {
                routes.MapRoute("Item", "item/{id}", new { controller = "Item", action = "Index", idtype = "item" });
                routes.MapRoute("Page", "page/{id}", new { controller = "Item", action = "Index", idtype = "page" });
            }
            else if (ConfigurationManager.AppSettings["IIIFState"] == "on")  // IIIF enabled
            {
                routes.MapRoute("IIIFManifest", "iiif/{itemId}/manifest", new { controller = "IIIF", action = "Manifest" });
                routes.MapRoute("IIIFTextManifest", "iiif/{itemId}/text/{pageSeq}", new { controller = "IIIF", action = "TextManifest" });
                routes.MapRoute("IIIFNameManifest", "iiif/{itemId}/names/{pageSeq}", new { controller = "IIIF", action = "NameManifest" });
                routes.MapRoute("Item", "item/{itemId}", new { controller = "IIIF", action = "Item" });
                routes.MapRoute("Page", "page/{pageId}", new { controller = "IIIF", action = "Page" });
            }
            else // toggle
            {
                routes.MapRoute("IIIFManifest", "iiif/{itemId}/manifest", new { controller = "IIIF", action = "Manifest" });
                routes.MapRoute("IIIFTextManifest", "iiif/{itemId}/text/{pageSeq}", new { controller = "IIIF", action = "TextManifest" });
                routes.MapRoute("IIIFNameManifest", "iiif/{itemId}/names/{pageSeq}", new { controller = "IIIF", action = "NameManifest" });
                routes.MapRoute("IIIFItem", "iiif/item/{itemId}", new { controller = "IIIF", action = "Item" });
                routes.MapRoute("IIIFPage", "iiif/page/{pageId}", new { controller = "IIIF", action = "Page" });
                routes.MapRoute("Item", "item/{id}", new { controller = "Item", action = "Index", idtype = "item" });
                routes.MapRoute("Page", "page/{id}", new { controller = "Item", action = "Index", idtype = "page" });
            }

            routes.MapRoute("PageThumb", "pagethumb/{pageid},{w},{h}", new { controller = "Page", action = "GetPageThumb" });
            routes.MapRoute("PageThumb-Default", "pagethumb/{pageid}", new { controller = "Page", action = "GetPageThumb" });
            routes.MapRoute("PageImage", "pageimage/{pageid}", new { controller = "Page", action = "GetPageImage" });

            routes.MapRoute("PageText", "pagetext/{pageid}", new { controller = "Page", action = "GetPageText" });
            routes.MapRoute("PageOCR", "pageocr/{pageid}", new { controller = "Page", action = "GetPageText" });

            routes.MapRoute("ItemText", "itemtext/{itemid}", new { controller = "Item", action = "GetItemText" });
            routes.MapRoute("ItemPdf", "itempdf/{itemid}", new { controller = "Item", action = "GetItemPdf" });
            routes.MapRoute("ItemImages", "itemimages/{itemid}", new { controller = "Item", action = "GetItemImages" });

            routes.MapRoute("PartText", "parttext/{partid}", new { controller = "Part", action = "GetPartText" });
            routes.MapRoute("PartPdf", "partpdf/{id}", new { controller = "Part", action = "GetPartPdf" });
            routes.MapRoute("PartImages", "partimages/{id}", new { controller = "Part", action = "GetPartImages" });
            routes.MapRoute("Part-Detail", "part/{partid}", new { controller = "Part", action = "Index" });

            routes.MapRoute("Bibliography", "bibliography/{titleid}", new { controller = "Bibliography", action = "Index" });

            routes.MapRoute("MODSDownload", "modsdownload/{type}/{id}", new { controller = "Download", action = "MODS" });
            routes.MapRoute("MODSDownloadOld", "modsdownload/{id}", new { controller = "Download", action = "MODS" });

            routes.MapRoute("BibTeXDownload", "bibtexdownload/{type}/{id}", new { controller = "Download", action = "BibTeX" });
            routes.MapRoute("BibTeXDownloadOld", "bibtexdownload/{id}", new { controller = "Download", action = "BibTeX" });

            routes.MapRoute("RISDownload", "risdownload/{type}/{id}", new { controller = "Download", action = "RIS" });
            routes.MapRoute("RISDownloadOld", "risdownload/{id}", new { controller = "Download", action = "RIS" });

            routes.MapRoute("CSLDownload", "csldownload/{type}/{id}", new { controller = "Download", action = "CSL" });

            routes.MapRoute("PDF", "pdf{folder}/{filename}", new { controller = "Download", action = "PDF" });

            routes.MapRoute("Item-Detail-Legacy", "itemdetails/{itemid}", new { controller = "Item", action = "Parts" });
            routes.MapRoute("Item-Detail", "item/{itemid}/parts", new { controller = "Item", action = "Parts" });

            routes.MapRoute("Recent", "recent/{top}/{lang}/{inst}", new {controller = "Recent", action = "Index", top = "100", lang = "", inst = "" });
            routes.MapRoute("RecentRSS-Legacy", "recentrss/{top}/{lang}/{inst}", new {controller = "Recent", action = "Rss", top = "100", lang = "", inst = "" });
            routes.MapRoute("RecentRSS", "recent/rss/{top}/{lang}/{inst}", new { controller = "Recent", action = "Rss", top = "100", lang = "", inst = "" });

            routes.MapRoute("BrowseCreator", "creator/{creatorid}/{sort}", new { controller = "Creator", action = "Index", sort = "title" });
            routes.MapRoute("BrowseSubject", "subject/{subject}/{sort}", new { controller = "Subject", action = "Index", sort = "title" });

            routes.MapRoute("Error-TitleNotFound", "titlenotfound", new { controller = "TitleNotFound", action = "Index" });
            routes.MapRoute("Error-TitleUnavailable", "titleunavailable", new { controller = "TitleUnavailable", action = "Index" });
            routes.MapRoute("Error-AuthorNotFound", "authornotfound", new { controller = "AuthorNotFound", action = "Index" });
            routes.MapRoute("Error-ItemNotFound", "itemnotfound", new { controller = "ItemNotFound", action = "Index" });
            routes.MapRoute("Error-ItemUnavailable", "itemunavailable", new { controller = "ItemUnavailable", action = "Index" });
            routes.MapRoute("Error-PageNotFound", "pagenotfound", new { controller = "PageNotFound", action = "Index"});
            routes.MapRoute("Error-General", "error", new { controller = "Error", action = "Index" });

            // Default route
            routes.MapRoute("Default-Home-Legacy", "default.aspx", new { controller = "Home", action = "Index" });
            routes.MapRoute("Default", "{controller}/{action}/{id}", new { controller = "Home", action = "Index", id = UrlParameter.Optional });

            //routes.MapRoute("CatchAll", "{*url}", new { controller = "PageNotFound", action = "Index" });
        }
    }
}