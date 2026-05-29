namespace SiakadKeuanganApi.Models;

public record CreateUktRequest(
    string MahasiswaId,
    decimal NominalUkt,
    string TahunAjaran
);

public record UpdateUktRequest(
    decimal NominalUkt,
    string TahunAjaran
);

public record CreateTagihanRequest(
    string MahasiswaId,
    string JenisTagihan,
    decimal JumlahTagihan,
    DateTime TanggalJatuhTempo
);

public record PembayaranRequest(
    string MahasiswaId,
    string TagihanId,
    decimal JumlahDibayar,
    string MetodeBayar,
    string? BuktiBayar
);

public record ApiResponse<T>(
    bool Success,
    string Message,
    T? Data,
    int? Count = null
);