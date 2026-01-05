using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimWebScraper.StaticTypes {
    public static class BobShopStaticType {
        public static readonly string locatorNewsLetterPopup = ".dotw-newsletter-popup-body";
        public static readonly string locatorCloseButtonName = "Close";
        public static readonly string locatorNotificationPopup = ".modal-header";
        public static readonly string locatorSearchBar = ".form-control.search-field.tt-input";
        public static readonly string locatorSearchButton = ".btn.btn-tangerine.search-button";
        public static readonly string locatorSearchResults = "product-card.loaded:not(.sponsored)";
        public static readonly string locatorProductName = ".product-card-title";
        public static readonly string locatorSellerName = ".seller-alias";
        public static readonly string locatorTotalPagesBar = ".tradelist-toolblock.optional.border-bottom.border-right.border-left.tradelist-toolblock-bottom";
        public static readonly string locatorSearchDept = ".tradelist-page-item.numeric-item";
    }
}
