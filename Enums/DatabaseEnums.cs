namespace ClassLibraryTicketManutenzione.Enums;

public static class DatabaseEnums
{
    public enum RuoloEnum
    {
        Amministratore = 1,
        Operatore = 2,
        Manutentore = 3
    }

    public enum StatoEnum
    {
        Ricevuta = 1,
        Accolta = 2,
        Respinta = 3,
        Elaborazione = 4,
        Conclusa = 5
    }

    public enum TipologiaEnum
    {
        Idraulico = 1,
        Elettrico = 2,
        Fognario = 3,
        Gas = 4,
        LineeDati = 5
    }
}
