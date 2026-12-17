using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;

namespace SporSalonu.UI.Altyapi
{
    // DevExpress'in hazır Türkçe dil paketi deneme sürümüyle gelmiyor.
    // Kullanıcının en sık gördüğü düğme ve menü yazıları, DevExpress'in Localizer sınıflarından
    // kalıtım alıp GetLocalizedString metodu ezilerek (override) Türkçeleştirilir.
    public class TurkceDuzenleyiciMetinleri : Localizer
    {
        public override string GetLocalizedString(StringId id)
        {
            return id switch
            {
                StringId.XtraMessageBoxOkButtonText => "Tamam",
                StringId.XtraMessageBoxCancelButtonText => "İptal",
                StringId.XtraMessageBoxYesButtonText => "Evet",
                StringId.XtraMessageBoxNoButtonText => "Hayır",
                StringId.DateEditToday => "Bugün",
                StringId.DateEditClear => "Temizle",
                StringId.OK => "Tamam",
                StringId.Cancel => "İptal",
                _ => base.GetLocalizedString(id)
            };
        }
    }

    public class TurkceTabloMetinleri : GridLocalizer
    {
        public override string GetLocalizedString(GridStringId id)
        {
            return id switch
            {
                GridStringId.FindControlFindButton => "Ara",
                GridStringId.FindControlClearButton => "Temizle",
                GridStringId.GridGroupPanelText => "Gruplamak için bir sütun başlığını buraya sürükleyin",
                GridStringId.FindNullPrompt => "Aranacak metni yazın...",
                GridStringId.MenuColumnSortAscending => "Artan sırala",
                GridStringId.MenuColumnSortDescending => "Azalan sırala",
                GridStringId.MenuColumnClearSorting => "Sıralamayı kaldır",
                GridStringId.MenuColumnGroup => "Bu sütuna göre grupla",
                GridStringId.MenuColumnUnGroup => "Gruplamayı kaldır",
                GridStringId.MenuColumnRemoveColumn => "Sütunu gizle",
                GridStringId.MenuColumnColumnCustomization => "Sütun seçici",
                GridStringId.MenuColumnBestFit => "En uygun genişlik",
                GridStringId.MenuColumnBestFitAllColumns => "Tüm sütunlar için en uygun genişlik",
                GridStringId.MenuColumnFilterEditor => "Filtre düzenleyici...",
                GridStringId.MenuColumnFindFilterShow => "Arama kutusunu göster",
                GridStringId.MenuColumnFindFilterHide => "Arama kutusunu gizle",
                GridStringId.MenuColumnAutoFilterRowShow => "Filtre satırını göster",
                GridStringId.MenuColumnAutoFilterRowHide => "Filtre satırını gizle",
                GridStringId.MenuGroupPanelShow => "Gruplama alanını göster",
                GridStringId.MenuGroupPanelHide => "Gruplama alanını gizle",
                GridStringId.MenuGroupPanelFullExpand => "Tümünü aç",
                GridStringId.MenuGroupPanelFullCollapse => "Tümünü kapat",
                GridStringId.MenuGroupPanelClearGrouping => "Gruplamayı temizle",
                GridStringId.MenuFooterSum => "Toplam",
                GridStringId.MenuFooterMin => "En küçük",
                GridStringId.MenuFooterMax => "En büyük",
                GridStringId.MenuFooterCount => "Sayı",
                GridStringId.MenuFooterAverage => "Ortalama",
                GridStringId.MenuFooterNone => "Yok",
                GridStringId.CustomizationCaption => "Sütun seçici",
                GridStringId.GridNewRowText => "Yeni satır eklemek için tıklayın",
                _ => base.GetLocalizedString(id)
            };
        }
    }
}
