namespace McQueenMotors.Client.State
{
    public class CarFilterState
    {
        //Denne property gemmer den fælles søgetekst, som brugeren indtaster i søgefeltet. Den er privat sat, så den kun kan ændres gennem SetSearchText-metoden.
        public string SearchText { get; private set; } = "";

        // Denne event bruges til at notificere andre dele af applikationen, når søgeteksten ændres. Det gør det muligt for komponenter at reagere på ændringer i søgeteksten.
        public event Action? OnChange;

        //Denne metode bruges til at opdatere søgeteksten. Den tager en ny værdi som parameter og sammenligner den med den nuværende søgetekst.
        //Hvis de er forskellige, opdateres SearchText, og OnChange-eventet udløses for at informere andre dele af applikationen om ændringen.
        public void SetSearchText(string value)
        {
            if (SearchText == value)
            { return; }

           SearchText = value;
            // Udløs OnChange-eventet for at informere andre dele af applikationen om ændringen i søgeteksten.
            OnChange?.Invoke();
        }
    }
}
