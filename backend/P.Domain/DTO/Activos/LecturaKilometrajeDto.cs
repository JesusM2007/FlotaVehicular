namespace P.Domain.DTO;

public record class LecturaKilometrajeDto(
    int IdLecturaUsoActivo, int IdActivo, decimal KilometrajeAcumulado,
    DateOnly FechaLectura, int IdUsuarioRegistro);
