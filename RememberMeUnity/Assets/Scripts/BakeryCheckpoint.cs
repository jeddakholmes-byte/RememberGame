using System;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        [Serializable] sealed class BakeryCheckpoint
        {
            public int first, second, matches, found, missedPairs, retries, hintFirst, hintSecond;
            public float tinTime, tinLimit, revealTime, orderTime;
            public bool tinClock, tinPause, orderPause, orderCardRead;
            public string pantryNote, orderNote, shown;
        }

        BakeryCheckpoint CaptureBakery() => !BakeryOpen ? null : new BakeryCheckpoint
        {
            first=bakeryFirstLid, second=bakerySecondLid, matches=bakeryMatches, found=bakeryFoundLids,
            missedPairs=bakeryMissedPairs, retries=bakeryRetries, hintFirst=bakeryHintFirst, hintSecond=bakeryHintSecond,
            tinTime=bakeryMemoryTime, tinLimit=bakeryTimeLimit, revealTime=bakeryRevealTime, orderTime=bakeryOrderSeconds,
            tinClock=bakeryClockStarted, tinPause=bakeryMemoryApology, orderPause=bakeryApology, orderCardRead=bakeryCardRead,
            pantryNote=bakeryMemoryNote, orderNote=bakeryApologyText, shown=lastBakeryDialogue
        };

        void RestoreBakery(BakeryCheckpoint save)
        {
            if (Bakery == null || Bakery.bakeryComplete) return;
            bool changedOrder = !Bakery.bakeryFiveOrders && Bakery.bakeryOrder65 >= 3 && Bakery.bakeryOrder65 <= 8;
            bool wasResuming=resumingChapter;
            resumingChapter=true;
            OpenBakery64();
            if (changedOrder)
            {
                bakeryOverlay.SetAsLastSibling();
                resumingChapter = wasResuming;
                return;
            }
            bakeryFirstLid=save.first;
            bakerySecondLid=save.second;
            bakeryMatches=save.matches;
            bakeryFoundLids=save.found;
            bakeryMissedPairs=save.missedPairs;
            bakeryRetries=save.retries;
            bakeryHintFirst=save.hintFirst;
            bakeryHintSecond=save.hintSecond;
            bakeryMemoryTime=save.tinTime;
            bakeryTimeLimit=save.tinLimit;
            bakeryRevealTime=save.revealTime;
            bakeryOrderSeconds=save.orderTime;
            bakeryClockStarted=save.tinClock;
            bakeryMemoryApology=save.tinPause;
            bakeryApology=save.orderPause;
            bakeryCardRead=save.orderCardRead;
            bakeryMemoryNote=save.pantryNote;
            bakeryApologyText=save.orderNote;
            lastBakeryDialogue=save.shown;
            PaintBakery();
            bakeryOverlay.SetAsLastSibling();
            resumingChapter=wasResuming;
        }
    }
}
