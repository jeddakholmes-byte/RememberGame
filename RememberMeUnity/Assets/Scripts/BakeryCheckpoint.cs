using System;

namespace RememberMe
{
    public sealed partial class KitchenPrototype
    {
        [Serializable] sealed class BakeryCheckpoint
        {
            public bool opened;
            public int first, second, matches, found, missedPairs, retries, hintFirst, hintSecond;
            public float tinTime, tinLimit, revealTime, orderTime;
            public bool tinClock, tinPause, orderPause, orderCardRead;
            public string pantryNote, orderNote, shown;
        }

        BakeryCheckpoint CaptureBakery() => !BakeryOpen ? null : new BakeryCheckpoint
        {
            opened=true, first=bakeryFirstLid, second=bakerySecondLid, matches=bakeryMatches, found=bakeryFoundLids,
            missedPairs=bakeryMissedPairs, retries=bakeryRetries, hintFirst=bakeryHintFirst, hintSecond=bakeryHintSecond,
            tinTime=bakeryMemoryTime, tinLimit=bakeryTimeLimit, revealTime=bakeryRevealTime, orderTime=bakeryOrderSeconds,
            tinClock=bakeryClockStarted, tinPause=bakeryMemoryApology, orderPause=bakeryApology, orderCardRead=bakeryCardRead,
            pantryNote=bakeryMemoryNote, orderNote=bakeryApologyText, shown=lastBakeryDialogue
        };

        void RestoreBakery(BakeryCheckpoint save)
        {
            if (save == null || Bakery == null || Bakery.bakeryComplete) return;
            // JsonUtility can deserialize a null nested checkpoint as an all-zero object.
            // Older genuine checkpoints have unset lids (-1), two different lids, or
            // an active round. Opening the bakery here would mutate the loaded order.
            if (!save.opened && save.first == 0 && save.second == 0 && save.matches == 0 &&
                save.found == 0 && save.missedPairs == 0 && save.retries == 0 && save.hintFirst == 0 &&
                save.hintSecond == 0 && save.tinTime == 0 && save.tinLimit == 0 && save.revealTime == 0 &&
                save.orderTime == 0 && !save.tinClock && !save.tinPause && !save.orderPause && !save.orderCardRead &&
                string.IsNullOrEmpty(save.pantryNote) && string.IsNullOrEmpty(save.orderNote) &&
                string.IsNullOrEmpty(save.shown)) return;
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
