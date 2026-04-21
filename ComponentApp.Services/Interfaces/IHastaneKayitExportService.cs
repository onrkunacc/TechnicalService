using ComponentApp.Common.DTO;

namespace ComponentApp.Services.Interfaces
{
    public interface IHastaneKayitExportService
    {
        byte[] CreatePdf(List<HastaneKayitRowDto> rows,  HastaneKayitFilterDto filter);
        byte[] CreateExcel(List<HastaneKayitRowDto> rows);
    }
}