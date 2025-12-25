using Photon.Pun;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace PvPEAK.UnlitDynamite.GameObjects
{
    internal class UnlitDynamite : ItemComponent
    {

        public Dynamite? dynamite;
        public Item? item;
        public void Awake()
        {
            base.Awake();
            item = GetComponent<Item>();
            dynamite = GetComponent<Dynamite>();
            item.OnPrimaryFinishedCast = (Action)Delegate.Combine(item.OnPrimaryFinishedCast, new Action(OnPrimaryFinishedCast));
            item.UIData.canPocket = true;
        }
        public override void OnInstanceDataSet()
        {
            if (dynamite.GetData<BoolItemData>(DataEntryKey.FlareActive).Value)
            {
                item.UIData.canPocket = false;
            }
        }

        public void OnPrimaryFinishedCast()
        {
            if (item.photonView.IsMine)
            {
                dynamite.lightFuseRadius = 10;
                item.UIData.canPocket = false;
            }
        }
    }
}
