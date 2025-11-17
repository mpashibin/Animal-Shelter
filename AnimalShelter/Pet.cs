//Author: Mady Pashibin
//Purpose: Manage the Pet Objects
//Date: 03/13/2024


using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace AnimalShelter
{
    internal class Pet
    {
        // Define Class Level Variables

        private int pPetID;
        private string pPetName;
        private string pPetType;
        private string pBreed;
        private string pColor;
        private string pPetGender;
        private decimal pPetAge;
        private decimal pPetWeight;
        private string pPetLocation;
        private string pDateFound;
        private string pAdoptionStatus;
        private string pPetDescription;
        private decimal pAdoptionPrice;

        public int PetID
        { get { return pPetID; } set { pPetID = value; } }

        public string PetName
        { get { return pPetName; } set { pPetName = value; } }

        public string PetType
        { get { return pPetType; } set { pPetType = value; } }

        public string Breed
        { get { return pBreed; } set { pBreed = value; } }

        public string Color
        { get { return pColor; } set { pColor = value; } }

        public string PetGender
        { get { return pPetGender; } set { pPetGender = value; } }

        public decimal PetAge
        { get { return pPetAge; } set { pPetAge = value; } }

        public decimal PetWeight
        { get { return pPetWeight; } set { pPetWeight = value; } }

        public string PetLocation
        { get { return pPetLocation; } set { pPetLocation = value; } }

        public string DateFound
        { get { return pDateFound; } set { pDateFound = value; } }

        public string AdoptionStatus
        { get { return pAdoptionStatus; } set { pAdoptionStatus = value; } }

        public string PetDescription
        { get { return pPetDescription; } set { pPetDescription = value; } }

        public decimal AdoptionPrice
        { get { return pAdoptionPrice; } set { pAdoptionPrice = value; } }

        // Default Constructor

        public Pet()
        {
            pPetID = 0;
            pPetName = string.Empty;
            pPetType = string.Empty;
            pBreed = string.Empty;
            pColor = string.Empty;
            pPetGender = string.Empty;
            pPetAge = 0;
            pPetWeight = 0;
            pPetLocation = string.Empty;
            pDateFound = string.Empty;
            pAdoptionStatus = string.Empty;
            pPetDescription = string.Empty;
            pAdoptionPrice = 0;
        }

        // Overload Constructor

        public Pet(int PetID)
        {
            pPetID = PetID;
            pPetName = string.Empty;
            pPetType = string.Empty;
            pBreed = string.Empty;
            pColor = string.Empty;
            pPetGender = string.Empty;
            pPetAge = 0;
            pPetWeight = 0;
            pPetLocation = string.Empty;
            pDateFound = string.Empty;
            pAdoptionStatus = string.Empty;
            pPetDescription = string.Empty;
            pAdoptionPrice = 0;
        }

        // Methods

        public string Pet_Description(decimal adoptionPrice)
        {
            return "Hi! My name is " + pPetName + ", and I am a " + pPetGender + " " + pPetType + " that is " + pColor + " colored. The shelter believes I am a " + pBreed + " breed that is about " + pPetAge +
                " years old and " + pPetWeight + " pounds. I was found on " + pDateFound + " near " + pPetLocation + " and can be described as being " + pPetDescription + ". I am currently " +
                pAdoptionStatus + ", and my adoption fee is $" + adoptionPrice + ". If interested, please apply online so that I can find my forever home!";
        }

    }
}
