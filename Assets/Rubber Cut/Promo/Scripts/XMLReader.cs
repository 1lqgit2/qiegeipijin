using UnityEngine;
using System.Collections;
using System.Xml;
using System;
using UnityEngine.UI;
public class XMLReader : MonoBehaviour 
{
	XmlNode MainNode;
	void Start()
	{
		StartCoroutine ("LoadAllCommonXML");

	}
	IEnumerator LoadAllCommonXML()
	{
		if (PromoAdManager.instance.isWifi_OR_Data_Availble ()) {
		//	Debug.Log ("------------------------XML Reader Start");	
			WWW xmlData = new WWW(PromoAdManager.instance.AllCommonUrl);
			yield return xmlData;
			if (xmlData.error != null) {
				// error, do something
				Debug.LogError("---------- error DoSomething");
			} else {
				// use the code I provided here :)
				Debug.Log("implement code");
				XmlDocument xmlDoc = new XmlDocument();
				try {
					xmlDoc.LoadXml (xmlData.text);
				} catch (Exception ex) {
					Debug.LogError ("----------------Error loading " + ":\n" + ex);
				} finally {
//					Debug.Log ("------------------------ loaded");
					//Read
					MainNode = xmlDoc.SelectSingleNode ("GameData");
					if (PromoAdManager.instance.IsPortrait) 
					{
						ReadAllCommonXmlDataPortrail ();
					} 
					else 
					{
						ReadAllCommonXmlDataLandscape ();
					}
					ReadAllCommonXmlDataCion ();

				}
			}

		}
		else
		{
			Debug.Log ("No Internet Connection to get XML data");
		}
	}


	XmlNode MoreGamesNode;
	XmlNode IconGameNode;
	XmlNode LandscapeNode;
	private void ReadAllCommonXmlDataPortrail()
	{

		Debug.Log("---------- ReadingXmlData ------------");
	/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
		/// ///////////////////moregame//////////////////////////////////////////////////////////////////////////////////////////
		if (MainNode.SelectSingleNode ("moregames") != null) {
			MoreGamesNode = MainNode.SelectSingleNode ("moregames");
			PromoAdManager.instance.MgImgLinkList.Clear ();
			for (int i = 0; i < 10; i++) {
				if (MoreGamesNode.Attributes.GetNamedItem ("mgImgLink" + (i + 1)) != null) {
					string mgLinkto = MoreGamesNode.Attributes.GetNamedItem ("mgImgLink" + (i + 1)).Value;
					PromoAdManager.instance.MgImgLinkList.Add (mgLinkto);
				}
			}

			PromoAdManager.instance.MgLinkToList.Clear ();
			for (int i = 0; i < PromoAdManager.instance.MgImgLinkList.Count; i++) {
				if (MoreGamesNode.Attributes.GetNamedItem ("mgLinkto" + (i + 1)) != null) {
					string mgLinkto = MoreGamesNode.Attributes.GetNamedItem ("mgLinkto" + (i + 1)).Value;
					PromoAdManager.instance.MgLinkToList.Add (mgLinkto);
				}
			}
			PromoAdManager.instance.MgImgList.Clear ();
			for (int i = 0; i < PromoAdManager.instance.MgImgLinkList.Count; i++) {
				PromoAdManager.instance.MgImgList.Add (null);
			}
			StartCoroutine (Downloadportrait (PromoAdManager.instance.MgImgLinkList [0], 0));
		}	
	}
	private void ReadAllCommonXmlDataCion()
	{

		Debug.Log ("---------- ReadingXmlData ------------");
		/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
		/// ///////////////////moregame//////////////////////////////////////////////////////////////////////////////////////////
		if (MainNode.SelectSingleNode ("iconpromo") != null) {
			IconGameNode = MainNode.SelectSingleNode ("iconpromo");
			PromoAdManager.instance.IconLinkList.Clear ();
			for (int i = 0; i < 10; i++) {
				if (IconGameNode.Attributes.GetNamedItem ("iconimg" + (i + 1)) != null) {
					string mgLinkto = IconGameNode.Attributes.GetNamedItem ("iconimg" + (i + 1)).Value;
					PromoAdManager.instance.IconLinkList.Add (mgLinkto);
				}
			}

			PromoAdManager.instance.IconToList.Clear ();
			for (int i = 0; i < PromoAdManager.instance.IconLinkList.Count; i++) {
				if (IconGameNode.Attributes.GetNamedItem ("iconLinkto" + (i + 1)) != null) {
					string mgLinkto = IconGameNode.Attributes.GetNamedItem ("iconLinkto" + (i + 1)).Value;
					PromoAdManager.instance.IconToList.Add (mgLinkto);
				}
			}
			PromoAdManager.instance.Iconlist.Clear ();
			for (int i = 0; i < PromoAdManager.instance.IconLinkList.Count; i++) {
				PromoAdManager.instance.Iconlist.Add (null);
			}
			StartCoroutine (DownloadiConImg (PromoAdManager.instance.IconLinkList [0], 0));
		}	
	}

	private void ReadAllCommonXmlDataLandscape()
	{

		Debug.LogError ("---------- ReadingXmlData ------------");
		/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
		/// ///////////////////moregame//////////////////////////////////////////////////////////////////////////////////////////
		if (MainNode.SelectSingleNode ("landscapepromo") != null) {
			MoreGamesNode = MainNode.SelectSingleNode ("landscapepromo");
			PromoAdManager.instance.LandLinkList.Clear ();
			for (int i = 0; i < 10; i++) {
				if (MoreGamesNode.Attributes.GetNamedItem ("landscImgLink" + (i + 1)) != null) {
					string mgLinkto = MoreGamesNode.Attributes.GetNamedItem ("landscImgLink" + (i + 1)).Value;
					PromoAdManager.instance.LandLinkList.Add (mgLinkto);
				}
			}

			PromoAdManager.instance.LandToList.Clear ();
			for (int i = 0; i < PromoAdManager.instance.LandLinkList.Count; i++) {
				if (MoreGamesNode.Attributes.GetNamedItem ("landLinkto" + (i + 1)) != null) {
					string mgLinkto = MoreGamesNode.Attributes.GetNamedItem ("landLinkto" + (i + 1)).Value;
					PromoAdManager.instance.LandToList.Add (mgLinkto);
				}
			}
			PromoAdManager.instance.LandList.Clear ();
			for (int i = 0; i < PromoAdManager.instance.LandLinkList.Count; i++) {
				PromoAdManager.instance.LandList.Add (null);
			}
			StartCoroutine (Downloadlandscape (PromoAdManager.instance.LandLinkList [0], 0));
		}	
	}

	/// <summary>
	/// T///////////////////////////////////////////////////////////////////////////////////////	/// </summary>
	int NextMGIndex=0;
	private IEnumerator Downloadportrait(string url,int Index)
	{
		int containIndex = IsFoundMGLink (Index);
		if (containIndex == -1) {
			NextMGIndex=Index+1;
			WWW menuAdView = new WWW (url);
			yield return menuAdView;
			Texture2D texture = menuAdView.texture;
			PromoAdManager.instance.MgImgList [Index] = Sprite.Create (texture, new Rect (0, 0, texture.width, texture.height), new Vector2 (0, 0));
			if (NextMGIndex < PromoAdManager.instance.MgLinkToList.Count) 
			{
				StartCoroutine (Downloadportrait (PromoAdManager.instance.MgImgLinkList [NextMGIndex], NextMGIndex));
			}
			if (NextMGIndex > PromoAdManager.instance.MgLinkToList.Count-1) {
				StartCoroutine (MenuAdPage.instance.LoadImg());
				MenuAdPage.instance.portraitloaded = true;
				StartCoroutine (RemoveCurrentApplink ());
				}
		} else {
			NextMGIndex=Index+1;
			PromoAdManager.instance.MgImgList [Index] = PromoAdManager.instance.MgImgList [containIndex];
			if (NextMGIndex < PromoAdManager.instance.MgLinkToList.Count) {
				StartCoroutine (Downloadportrait (PromoAdManager.instance.MgImgLinkList [NextMGIndex], NextMGIndex));
			}
			yield break;
		
		}
	
	}
	/// <summary>icon
	/// D////////////////////////////////////////////////////////////////////////////////////////////////	/// </summary>
	/// <returns><c>true</c> if this instance is found MG link the specified Index; otherwise, <c>false</c>.</returns>
	/// <param name="Index">Index.</param>
	/// 
	 int NextIConIndex=0;
	private IEnumerator DownloadiConImg(string url,int Index)
	{
		int containIndex = IsFoundicLink (Index);
		if (containIndex == -1) {
			NextIConIndex=Index+1;
			WWW menuAdView = new WWW (url);
			yield return menuAdView;
			Texture2D texture = menuAdView.texture;
			PromoAdManager.instance.Iconlist [Index] = Sprite.Create (texture, new Rect (0, 0, texture.width, texture.height), new Vector2 (0, 0));
			if (NextIConIndex < PromoAdManager.instance.IconToList.Count) 
			{
				StartCoroutine (DownloadiConImg (PromoAdManager.instance.IconLinkList [NextIConIndex], NextIConIndex));
			}
			if (NextIConIndex > PromoAdManager.instance.IconToList.Count-1) {
				PromoAdManager.instance.IconLoaded = true;

			}
		} else {
			NextIConIndex=Index+1;
			PromoAdManager.instance.Iconlist [Index] = PromoAdManager.instance.Iconlist [containIndex];
			if (NextIConIndex < PromoAdManager.instance.IconToList.Count) {
				StartCoroutine (DownloadiConImg (PromoAdManager.instance.IconLinkList [NextIConIndex], NextIConIndex));
			}
			yield break;

		}

	}

	int NextLandIndex=0;
	private IEnumerator Downloadlandscape(string url,int Index)
	{
		int containIndex = IsFoundlaLink (Index);
		if (containIndex == -1) {
			NextLandIndex=Index+1;
			WWW menuAdView = new WWW (url);
			yield return menuAdView;
			Texture2D texture = menuAdView.texture;
			PromoAdManager.instance.LandList [Index] = Sprite.Create (texture, new Rect (0, 0, texture.width, texture.height), new Vector2 (0, 0));
			if (NextLandIndex < PromoAdManager.instance.LandToList.Count) 
			{
				StartCoroutine (Downloadlandscape (PromoAdManager.instance.LandLinkList [NextLandIndex], NextLandIndex));
			}
			if (NextLandIndex > PromoAdManager.instance.LandToList.Count-1) {
				StartCoroutine (MenuAdPage.instance.Loadland());
				MenuAdPage.instance.LandscapeLoaded = true;
			}
		} else {
			NextLandIndex=Index+1;
			PromoAdManager.instance.LandList [Index] = PromoAdManager.instance.LandList [containIndex];
			if (NextLandIndex < PromoAdManager.instance.LandToList.Count) {
				StartCoroutine (Downloadlandscape (PromoAdManager.instance.LandLinkList [NextLandIndex], NextLandIndex));
			}
			yield break;

		}

	}

	/// <summary>
	/// D	/// </summary> portrait
	/// <returns><c>true</c> if this instance is found MG link the specified Index; otherwise, <c>false</c>.</returns>
	/// <param name="Index">Index.</param>
	private int IsFoundMGLink(int Index)
	{
		for (int i = 0; i < PromoAdManager.instance.MgImgLinkList.Count; i++) {
			if (Index!=i && PromoAdManager.instance.MgImgLinkList [Index] == PromoAdManager.instance.MgImgLinkList [i] && PromoAdManager.instance.MgImgList [i]!=null) {
				return i;
			}			
		}
		return -1;
	}
	/// <summary> icon
	/// Determines whether this instance is found MG link the specified Index.
	/// </summary>
	/// <returns><c>true</c> if this instance is found MG link the specified Index; otherwise, <c>false</c>.</returns>
	/// <param name="Index">Index.</param>
	private int IsFoundicLink(int Index)
	{
		for (int i = 0; i < PromoAdManager.instance.IconLinkList.Count; i++) {
			if (Index!=i && PromoAdManager.instance.IconLinkList [Index] == PromoAdManager.instance.IconLinkList [i] && PromoAdManager.instance.Iconlist [i]!=null) {
				return i;
			}			
		}
		return -1;
	}
	/// <summary>landscape
	/// D/	/// </summary>
	/// <returns><c>true</c> if this instance is found MG link the specified Index; otherwise, <c>false</c>.</returns>
	/// <param name="Index">Index.</param>
	private int IsFoundlaLink(int Index)
	{
		for (int i = 0; i < PromoAdManager.instance.LandLinkList.Count; i++) {
			if (Index!=i && PromoAdManager.instance.LandLinkList [Index] == PromoAdManager.instance.LandLinkList [i] && PromoAdManager.instance.LandList [i]!=null) {
				return i;
			}			
		}
		return -1;
	}

	IEnumerator RemoveCurrentApplink()
	{
		
		yield return new WaitForSeconds(5);
		for(int i =0 ;i >PromoAdManager.instance.MgLinkToList.Count;i++)
		{
			Debug.Log ("+++++++++++++++++++++++");
			Debug.Log ("checking");
			if(PromoAdManager.instance.MgLinkToList[i].Contains("com.FridayBoxGames.AxeHit"))
			{
				PromoAdManager.instance.MgImgLinkList.RemoveAt (i);
				PromoAdManager.instance.MgImgList.RemoveAt (i);
				PromoAdManager.instance.MgImgLinkList.RemoveAt (i);
			}
		}


	

	}
}
