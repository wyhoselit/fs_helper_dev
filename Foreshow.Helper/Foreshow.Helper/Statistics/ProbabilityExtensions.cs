// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ProbabilityExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   Probability Extensions
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper
{
    #region

    using System;

    #endregion

    /// <summary>
    ///     Probability Extensions
    /// </summary>
    public static class ProbabilityExtensions
    {
        // http://www.remondo.net/bayes-theorem-conditional-probability-example-csharp/
        /// <summary>
        /// Bayeses the theorem.
        /// </summary>
        /// <param name="pA">
        /// The p a.
        /// </param>
        /// <param name="pBa">
        /// The p ba.
        /// </param>
        /// <param name="pNotA">
        /// The p not a.
        /// </param>
        /// <returns>
        /// The <see cref="double"/>.
        /// </returns>
        public static double BayesTheorem(this double pA, double pBa, double pNotA)
        {
            // Bayes' Theorem helps us find the probability of something happening 
            // given some kind of related test. It is often called the holy grail 
            // of and statistics and is widely used whenever we need to calculate 
            // with some degree of uncertainty, like in finance and artificial intelligence.
            var posterior = pA * pBa / (pA * pBa + (1 - pA) * (1 - pNotA));
            return posterior;
        }

        /// <summary>
        /// Binomials the probability.
        /// </summary>
        /// <param name="trials">
        /// The trials.
        /// </param>
        /// <param name="successProbability">
        /// The success probability.
        /// </param>
        /// <param name="successes">
        /// The successes.
        /// </param>
        /// <returns>
        /// The <see cref="double"/>.
        /// </returns>
        public static double BinomialProbability(this int trials, double successProbability, int successes)
        {
            // The extension method below takes three arguments. 
            // First we want to know the number of trials in this experiment 
            // (e.g. number of coin flips). 
            // Second we need to know the probability of a successful outcome of 
            // each trial (e.g. heads). 
            // Finally we take the value of the exact number of successful 
            // outcomes we want to calculate the probability of 
            // (e.g. three times heads in this trial). 
            // Now all what's left is to calculate the probability by applying the formula.

            // * http://www.remondo.net/binomial-probability-distribution-example-csharp/
            // * A statistical binomial experiment (or Bernoulli trial) is a fixed number 
            // * of independent trials with a binary outcome. 
            // * That is a success or failure outcome with a constant probability for 
            // * each trial. 
            // * E.g. we flip a fair or loaded coin ten times and it can land on either 
            // * heads or tails. 
            // * If we want to calculate the probability that we throw heads exactly 
            // * three times out of these ten flips, we are asking for the binomial 
            // * probability of this occurrence.
            var possibilities = trials.Factorial() / ((trials - successes).Factorial() * successes.Factorial());

            var result = possibilities * Math.Pow(successProbability, successes)
                         * Math.Pow(1 - successProbability, trials - successes);

            return result;
        }

        /// <summary>
        /// Factorials the specified x.
        /// </summary>
        /// <param name="x">
        /// The x.
        /// </param>
        /// <returns>
        /// The <see cref="int"/>.
        /// </returns>
        public static int Factorial(this int x)
        {
            // We need to calculate the factorial a few times in this formula (like n!), 
            // so let's tackle this first. The factorial of for instance the number 4 
            // is equal to 4 * 3 * 2 * 1. So the math is pretty straight forward as 
            // you can see in this recursive extension method:
            return x <= 1 ? 1 : x * Factorial(x - 1);
        }
    }
}