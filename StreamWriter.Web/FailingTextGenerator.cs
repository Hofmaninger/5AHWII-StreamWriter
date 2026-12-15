namespace StreamWriter.Web
{
    public class FailingTextGenerator : IDailyChallengeTextGenerator
    {
        private readonly double _ratio;
        private readonly IDailyChallengeTextGenerator _inner;


        public FailingTextGenerator(double ratio, IDailyChallengeTextGenerator inner)
        {
            _ratio = ratio;
            _inner = inner;
        }

        public Task<string> GetText()
        {
            if(new Random().NextDouble() < _ratio)
            {
                throw new Exception("failure");
            }
            return _inner.GetText();
        }
    }
}
