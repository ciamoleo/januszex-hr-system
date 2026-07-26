CREATE PROCEDURE dbo.RejestrujWyplate
(
@PrzepracowaneGodziny int,
@Data DATE,
@IdPracownika int,
@KwotaDoWyplaty DECIMAL(10, 2)
)

AS
BEGIN
	INSERT INTO WYPLATY (IdPracownika, WymiarGodzin, DataWyplaty, KwotaDoWyplaty)
	VALUES (@IdPracownika, @PrzepracowaneGodziny, @Data, @KwotaDoWyplaty)
END;
