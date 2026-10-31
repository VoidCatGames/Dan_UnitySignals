using System;
using System.Collections.Generic;
using DGP.UnitySignals.Collections;
using DGP.UnitySignals.Signals;
using NUnit.Framework;

namespace DGP.UnitySignals.Editor.Tests
{
    public class SignalTransactionTests
    {
        [Test]
        public void TestTransactionDeliversOnDispose()
        {
            int invoked = 0;
            var signal = new IntegerValueSignal(10);

            signal.AddObserver((sender, oldValue, newValue) => invoked++);

            using (SignalTransaction.Begin()) {
                signal.Value = 20;
                Assert.AreEqual(0, invoked);
                Assert.AreEqual(20, signal.Value);
            }

            Assert.AreEqual(1, invoked);
            Assert.IsFalse(SignalTransaction.IsActive);
        }

        [Test]
        public void TestTransactionMultipleSignals()
        {
            int invoked1 = 0;
            int invoked2 = 0;
            int invoked3 = 0;

            var signal1 = new IntegerValueSignal(10);
            var signal2 = new FloatValueSignal(5.0f);
            var signal3 = new StringValueSignal("hello");

            signal1.AddObserver((sender, oldValue, newValue) => invoked1++);
            signal2.AddObserver((sender, oldValue, newValue) => invoked2++);
            signal3.AddObserver((sender, oldValue, newValue) => invoked3++);

            using (SignalTransaction.Begin()) {
                signal1.Value = 20;
                signal2.Value = 10.0f;
                signal3.Value = "world";

                Assert.AreEqual(0, invoked1 + invoked2 + invoked3);
            }

            Assert.AreEqual(1, invoked1);
            Assert.AreEqual(1, invoked2);
            Assert.AreEqual(1, invoked3);
        }

        [Test]
        public void TestTransactionWithUnchangedValue()
        {
            int invoked = 0;
            var signal = new IntegerValueSignal(10);

            signal.AddObserver((sender, oldValue, newValue) => invoked++);

            using (SignalTransaction.Begin()) {
                signal.Value = 10;
            }

            Assert.AreEqual(0, invoked);
        }

        [Test]
        public void TestTransactionMultipleSetsOnSameSignal()
        {
            int invoked = 0;
            int capturedOld = 0;
            int capturedNew = 0;

            var signal = new IntegerValueSignal(10);

            signal.AddObserver((sender, oldValue, newValue) => {
                invoked++;
                capturedOld = oldValue;
                capturedNew = newValue;
            });

            using (SignalTransaction.Begin()) {
                signal.Value = 20;
                signal.Value = 30;
                signal.Value = 40;

                Assert.AreEqual(40, signal.Value);
            }

            Assert.AreEqual(1, invoked);
            Assert.AreEqual(10, capturedOld);
            Assert.AreEqual(40, capturedNew);
        }

        [Test]
        public void TestTransactionValueThatReturnsToStartIsNotNotified()
        {
            int invoked = 0;
            var signal = new IntegerValueSignal(100);

            signal.AddObserver((sender, oldValue, newValue) => invoked++);

            using (SignalTransaction.Begin()) {
                signal.Value = 50;
                signal.Value = 100;
            }

            Assert.AreEqual(0, invoked);
        }

        [Test]
        public void TestTransactionReferenceSignal()
        {
            int invoked = 0;
            var obj1 = new object();
            var obj2 = new object();

            var signal = new ReferenceSignal<object>(obj1);

            signal.AddObserver((sender, oldValue, newValue) => invoked++);

            using (SignalTransaction.Begin()) {
                signal.Value = obj2;
                Assert.AreEqual(0, invoked);
                Assert.AreEqual(obj2, signal.Value);
            }

            Assert.AreEqual(1, invoked);
        }

        [Test]
        public void TestTransactionMixedChangedAndUnchanged()
        {
            int invoked1 = 0;
            int invoked2 = 0;
            int invoked3 = 0;

            var signal1 = new IntegerValueSignal(10);
            var signal2 = new IntegerValueSignal(20);
            var signal3 = new IntegerValueSignal(30);

            signal1.AddObserver((sender, oldValue, newValue) => invoked1++);
            signal2.AddObserver((sender, oldValue, newValue) => invoked2++);
            signal3.AddObserver((sender, oldValue, newValue) => invoked3++);

            using (SignalTransaction.Begin()) {
                signal1.Value = 100;
                signal2.Value = 20;
                signal3.Value = 300;
            }

            Assert.AreEqual(1, invoked1);
            Assert.AreEqual(0, invoked2);
            Assert.AreEqual(1, invoked3);
        }

        [Test]
        public void TestTransactionDoubleDisposeIsSafe()
        {
            int invoked = 0;
            var signal = new IntegerValueSignal(10);

            signal.AddObserver((sender, oldValue, newValue) => invoked++);

            var transaction = SignalTransaction.Begin();
            signal.Value = 20;

            transaction.Dispose();
            Assert.AreEqual(1, invoked);

            transaction.Dispose();
            Assert.AreEqual(1, invoked);
            Assert.IsFalse(SignalTransaction.IsActive);
        }

        [Test]
        public void TestNestedTransactionsDeliverWhenOutermostEnds()
        {
            int invoked = 0;
            var signal = new IntegerValueSignal(10);

            signal.AddObserver((sender, oldValue, newValue) => invoked++);

            using (SignalTransaction.Begin()) {
                using (SignalTransaction.Begin()) {
                    signal.Value = 20;
                }

                Assert.AreEqual(0, invoked);
                signal.Value = 30;
            }

            Assert.AreEqual(1, invoked);
        }

        [Test]
        public void TestTransactionNotifiesInOrderSignalsWereFirstChanged()
        {
            var log = new List<string>();
            var first = new IntegerValueSignal();
            var second = new IntegerValueSignal();

            first.AddObserver((int value) => log.Add("first"));
            second.AddObserver((int value) => log.Add("second"));

            using (SignalTransaction.Begin()) {
                second.Value = 1;
                first.Value = 1;
                second.Value = 2;
            }

            CollectionAssert.AreEqual(new[] { "second", "first" }, log);
        }

        [Test]
        public void TestComputedSignalReadsFreshValueDuringTransaction()
        {
            var firstName = new StringValueSignal("John");
            var lastName = new StringValueSignal("Doe");
            var fullName = new ComputedSignal<string>(() => $"{firstName.Value} {lastName.Value}");

            using (SignalTransaction.Begin()) {
                firstName.Value = "Bob";
                Assert.AreEqual("Bob Doe", fullName.Value);
            }

            Assert.AreEqual("Bob Doe", fullName.Value);
        }

        [Test]
        public void TestComputedSignalNotifiesOnceForTransaction()
        {
            var firstName = new StringValueSignal("John");
            var lastName = new StringValueSignal("Doe");
            var fullName = new ComputedSignal<string>(() => $"{firstName.Value} {lastName.Value}");

            var notifications = new List<(string oldValue, string newValue)>();
            fullName.AddObserver((sender, oldValue, newValue) => notifications.Add((oldValue, newValue)));

            using (SignalTransaction.Begin()) {
                firstName.Value = "Bob";
                lastName.Value = "Johnson";
            }

            Assert.AreEqual(1, notifications.Count);
            Assert.AreEqual(("John Doe", "Bob Johnson"), notifications[0]);
        }

        [Test]
        public void TestListEventsReplayInOrderBeforeSignalNotification()
        {
            var log = new List<string>();
            var list = new ObservableList<string>();

            list.ItemAdded += (item, index) => log.Add($"added {item}@{index}");
            list.ItemRemoved += (item, index) => log.Add($"removed {item}@{index}");
            list.AddObserver((IReadOnlyList<string> value) => log.Add($"changed {value.Count}"));

            using (SignalTransaction.Begin()) {
                list.Add("a");
                list.Add("b");
                list.RemoveAt(0);

                Assert.AreEqual(0, log.Count);
            }

            CollectionAssert.AreEqual(new[] { "added a@0", "added b@1", "removed a@0", "changed 1" }, log);
        }

        [Test]
        public void TestDictionaryEventsAreDeferred()
        {
            var log = new List<string>();
            var dictionary = new ObservableDictionary<string, int>();

            dictionary.ItemAdded += (key, value) => log.Add($"added {key}");
            dictionary.ItemReplaced += (key, oldValue, newValue) => log.Add($"replaced {key}");
            dictionary.AddObserver((IReadOnlyDictionary<string, int> value) => log.Add("changed"));

            using (SignalTransaction.Begin()) {
                dictionary.Add("hp", 100);
                dictionary["hp"] = 50;

                Assert.AreEqual(0, log.Count);
            }

            CollectionAssert.AreEqual(new[] { "added hp", "replaced hp", "changed" }, log);
        }

        [Test]
        public void TestAddRangeNotifiesSignalObserversOnce()
        {
            int notifications = 0;
            int itemsAdded = 0;
            var list = new ObservableList<int>();

            list.ItemAdded += (item, index) => itemsAdded++;
            list.AddObserver((IReadOnlyList<int> value) => notifications++);

            list.AddRange(new[] { 1, 2, 3, 4, 5 });

            Assert.AreEqual(5, itemsAdded);
            Assert.AreEqual(1, notifications);
        }

        [Test]
        public void TestChangeDuringDeliveryIsQueuedForNextWave()
        {
            var log = new List<string>();
            var hp = new IntegerValueSignal(100);
            var isDead = new BooleanValueSignal();

            hp.AddObserver((int value) => {
                log.Add("hp observer 1");
                isDead.Value = value <= 0;
            });
            hp.AddObserver((int value) => log.Add("hp observer 2"));
            isDead.AddObserver((bool value) => log.Add("isDead observer"));

            using (SignalTransaction.Begin()) {
                hp.Value = 0;
            }

            CollectionAssert.AreEqual(new[] { "hp observer 1", "hp observer 2", "isDead observer" }, log);
            Assert.IsTrue(isDead.Value);
        }

        [Test]
        public void TestScopeOpenedDuringDeliveryJoinsRunningDelivery()
        {
            var log = new List<string>();
            var trigger = new IntegerValueSignal();
            var list = new ObservableList<int>();

            trigger.AddObserver((int value) => {
                list.AddRange(new[] { 1, 2 });
                log.Add("trigger observer 1");
            });
            trigger.AddObserver((int value) => log.Add("trigger observer 2"));
            list.AddObserver((IReadOnlyList<int> value) => log.Add("list observer"));

            using (SignalTransaction.Begin()) {
                trigger.Value = 1;
            }

            CollectionAssert.AreEqual(new[] { "trigger observer 1", "trigger observer 2", "list observer" }, log);
        }

        [Test]
        public void TestObserverCycleStopsAfterMaxWaves()
        {
            var a = new IntegerValueSignal();
            var b = new IntegerValueSignal();

            a.AddObserver((int value) => b.Value++);
            b.AddObserver((int value) => a.Value++);

            Assert.Throws<InvalidOperationException>(() => {
                using (SignalTransaction.Begin()) {
                    a.Value = 1;
                }
            });

            Assert.IsFalse(SignalTransaction.IsActive);

            a.ClearObservers();
            b.ClearObservers();

            int invoked = 0;
            a.AddObserver((int value) => invoked++);
            a.Value = -1;

            Assert.AreEqual(1, invoked);
        }

        [Test]
        public void TestThrowingObserverDoesNotBlockOtherSignals()
        {
            int invoked = 0;
            var throwing = new IntegerValueSignal();
            var other = new IntegerValueSignal();

            throwing.AddObserver((int value) => throw new InvalidOperationException("boom"));
            other.AddObserver((int value) => invoked++);

            var exception = Assert.Throws<InvalidOperationException>(() => {
                using (SignalTransaction.Begin()) {
                    throwing.Value = 1;
                    other.Value = 1;
                }
            });

            Assert.AreEqual("boom", exception.Message);
            Assert.AreEqual(1, invoked);
            Assert.IsFalse(SignalTransaction.IsActive);
        }

        [Test]
        public void TestSeveralThrowingObserversAreAggregated()
        {
            var first = new IntegerValueSignal();
            var second = new IntegerValueSignal();

            first.AddObserver((int value) => throw new InvalidOperationException("first"));
            second.AddObserver((int value) => throw new ArgumentException("second"));

            var exception = Assert.Throws<AggregateException>(() => {
                using (SignalTransaction.Begin()) {
                    first.Value = 1;
                    second.Value = 1;
                }
            });

            Assert.AreEqual(2, exception.InnerExceptions.Count);
        }

        [Test]
        public void TestExceptionInScopeStillDeliversNotifications()
        {
            int invoked = 0;
            var signal = new IntegerValueSignal(10);

            signal.AddObserver((int value) => invoked++);

            try {
                using (SignalTransaction.Begin()) {
                    signal.Value = 20;
                    throw new InvalidOperationException();
                }
            } catch (InvalidOperationException) { }

            Assert.AreEqual(20, signal.Value);
            Assert.AreEqual(1, invoked);
        }

        [Test]
        public void TestSignalDisposedDuringTransactionIsNotNotified()
        {
            int invoked = 0;
            var signal = new IntegerValueSignal(10);

            signal.SignalValueChanged += (sender, oldValue, newValue) => invoked++;

            using (SignalTransaction.Begin()) {
                signal.Value = 20;
                signal.Dispose();
            }

            Assert.AreEqual(0, invoked);
        }
    }
}
