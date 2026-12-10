using System.Collections;
using System.Collections.Generic;
using UnityEngine.TestTools;
using UnityEditor.TestTools;
using System.Net;
using Mirror;
using NUnit.Framework;
namespace SoftwareGuys.Tests
{
    public class LanRoomTests
    {
        [TestCase("guys-7k4p8r","7K4P8R")][TestCase("7k4p8r","7K4P8R")][TestCase("  GUYS 7K4P8R  ","7K4P8R")][TestCase("GUYSAB","GUYSAB")]
        public void HumanRoomCodesNormalize(string input,string expected)=>Assert.AreEqual(expected,RoomCode.Normalize(input));
        [TestCase("")][TestCase("127.0.0.1")][TestCase("ABC")][TestCase("OOOOOO")][TestCase("GUYS-123456")][TestCase("<ABCD>")]
        public void InvalidRoomCodesAreRejected(string input)=>Assert.AreEqual("",RoomCode.Normalize(input));
        [Test]public void GeneratedCodesAreSixSymbolsAndNotDerivedFromAddresses()
        {var seen=new HashSet<string>();for(int i=0;i<2000;i++){string code=RoomCode.NewCode();Assert.AreEqual(6,code.Length);Assert.AreEqual(code,RoomCode.Normalize(code));seen.Add(code);StringAssert.StartsWith("GUYS-",RoomCode.Display(code));}Assert.Greater(seen.Count,1900);}
        [Test]public void CodeAndVersionMustBothMatch()
        {Assert.IsTrue(RoomCode.Accepts("ABCDEF","guys-abcdef",RoomCode.Protocol));Assert.IsFalse(RoomCode.Accepts("ABCDEF","ABCDEG",RoomCode.Protocol));Assert.IsFalse(RoomCode.Accepts("ABCDEF","ABCDEF",RoomCode.Protocol-1));Assert.IsFalse(RoomCode.Accepts("","",RoomCode.Protocol));}
        [Test]public void DirectedBroadcastUsesTheActualNetworkMask()
        {Assert.AreEqual("192.168.43.255",LanRoomDiscovery.DirectedBroadcast(IPAddress.Parse("192.168.43.20"),IPAddress.Parse("255.255.255.0")).ToString());Assert.AreEqual("172.20.10.15",LanRoomDiscovery.DirectedBroadcast(IPAddress.Parse("172.20.10.7"),IPAddress.Parse("255.255.255.240")).ToString());}
        [Test]public void ClosedAndFullRoomsHaveDistinctReplies()
        {Assert.AreEqual(0,RoomCode.JoinStatus(true,1,4));Assert.AreEqual(1,RoomCode.JoinStatus(true,4,4));Assert.AreEqual(2,RoomCode.JoinStatus(false,1,4));}
        [UnityTest]public IEnumerator DiscoveryAndAuthenticationRoundTripThroughMirror()
        {
            yield return new EnterPlayMode();
            using(var writer=NetworkWriterPool.Get())
            {writer.Write(new LanRoomRequest{protocol=RoomCode.Protocol,code="ABCDEF"});using(var reader=NetworkReaderPool.Get(writer.ToArraySegment())){var r=reader.Read<LanRoomRequest>();Assert.AreEqual("ABCDEF",r.code);Assert.AreEqual(RoomCode.Protocol,r.protocol);}}
            using(var writer=NetworkWriterPool.Get())
            {writer.Write(new LanRoomResponse{protocol=RoomCode.Protocol,code="ABCDEF",port=41234,status=2});using(var reader=NetworkReaderPool.Get(writer.ToArraySegment())){var r=reader.Read<LanRoomResponse>();Assert.AreEqual(41234,r.port);Assert.AreEqual(2,r.status);}}
            using(var writer=NetworkWriterPool.Get())
            {writer.Write(new RoomAuthRequest{protocol=RoomCode.Protocol,code="ABCDEF"});using(var reader=NetworkReaderPool.Get(writer.ToArraySegment()))Assert.AreEqual("ABCDEF",reader.Read<RoomAuthRequest>().code);}
            yield return new ExitPlayMode();
        }
    }
}
