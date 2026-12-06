COZYSHOPS VOL.3 LITE - 10 FREE BOOKSTORE PROPS
A free sampler from CozyShops Vol.3 - Stylized Bookstore
by Sari3D
==================================================


WHAT'S INSIDE
-------------

  10 individual prop prefabs
      7 book props: medium, large classic and extra-large hardcovers,
      a small paperback, an open book, a shelf stack and a book stand.
      3 furniture and decor props: a side table, a crate of books and a
      pencil cup.

  A small demo scene
      Two reading-corner vignettes built only from these 10 props: a side
      table with an open book, a book on its stand and a pencil cup, and a
      crate of books being unpacked next to a stack and a few upright
      hardcovers. The isometric camera (Cam_Isometric) is active; a
      first-person camera (Cam_FirstPerson) is included but disabled -
      enable it to switch. The other disabled cameras (Cam_Cover, Cam_Icon,
      Cam_Shot_*) are the angles used for the store images.

Every prop is a standalone prefab. Nothing depends on the demo scene.


THIS IS THE FREE VERSION
------------------------

These 10 props are a taster from the full pack:

  CozyShops Vol.3 - Stylized Bookstore
  50 props + 8 composite prefabs + 8 room pieces + a furnished demo scene.

The full pack adds hardcovers in four sizes and three colors each,
paperbacks, ready-made shelf rows and floor stacks, tall and island
bookcases, a checkout counter, display table, club armchair, rolling
ladder, library steps, book cart, magazine and spinner racks, floor and
banker's lamps, a desk globe, a typewriter, a sleeping cat and eight
stocked composite units - everything needed to build a complete bookstore.

  Full pack:  https://assetstore.unity.com/packages/slug/425054


TECHNICAL
---------

  Render pipeline    Universal Render Pipeline (URP)
  Unity version      6000.0 LTS and up
  Textures           One 512x512 color atlas (the same atlas as the full pack)
  Materials          1 - M_CozyShops_Bookstore (opaque, atlas-based)
  Triangle counts    102 - 716 per prop
  Demo scene         ~2,600 triangles as furnished
  Colliders          Box collider on solid props; non-convex mesh
                     collider on the side table, book stand and crate
  Scale              1 unit = 1 meter, real-world proportions
  Scripts            None
  Rigging/animation  None - static props


NAMING
------

  BK_                mesh prefix for books (and the book stand)
  SM_ / MD_          mesh prefix by size class (small / medium)
  P_CozyShops_       prefabs
  M_CozyShops_       materials
  T_CozyShops_       textures


NOTES
-----

Everything shares one material.
  All 10 props use the same material and atlas, so they batch well
  together in a scene.

Props sit on their base.
  Every prop's pivot is on its base, so props drop straight onto a floor
  or tabletop at the right height.

Colliders follow the shape where it matters.
  The side table, book stand and crate use a non-convex mesh collider,
  so books rest on the lower shelf, against the stand and inside the
  crate. Unity does not allow a non-convex mesh collider on a Rigidbody:
  if you make one of these props dynamic, switch its collider to Convex.

Using Lite alongside the full pack.
  The full pack ships its own copy of the atlas and material in its own
  folder. If you own both, the props are identical - you can keep using
  the Lite prefabs or delete the CozyShops_Vol3_Lite folder.


LIGHTING AND POST-PROCESSING
----------------------------

The demo scene uses a realtime directional light with soft shadows,
trilight ambient and a Global Volume (VP_CozyShops_Bookstore_Lite_Demo:
soft bloom, tonemapping off). Shadow quality and distance come from your
project's URP asset, not from this pack - if the scene shows no shadows,
enable Main Light shadows in your URP asset.


IF PROPS APPEAR PINK
--------------------

That means the project is not using URP, or the materials need upgrading.
Check that a URP asset is assigned under Project Settings > Graphics, or
use Edit > Rendering > Materials > Convert Selected Built-in Materials to
URP.


SUPPORT
-------

Questions, requests or bug reports:  serhatsari@live.com

If you find these useful, the full pack is one click away - and a rating on
either one genuinely helps.


--------------------------------------------------
CozyShops is a series of stylized shop prop packs. Each volume ships with
its own atlas and palette and works entirely on its own.
