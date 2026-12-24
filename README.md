# Terraria Map Editor - BinaryConstruct

[![Build status](https://ci.appveyor.com/api/projects/status/xi3k3j54un10a0o4?svg=true)](https://ci.appveyor.com/project/BinaryConstruct/terraria-map-editor) [![GitHub Version](https://img.shields.io/github/tag/TEdit/Terraria-Map-Editor.svg?label=GitHub)](https://github.com/TEdit/Terraria-Map-Editor) [![CodeFactor](https://www.codefactor.io/repository/github/tedit/terraria-map-editor/badge)](https://www.codefactor.io/repository/github/tedit/terraria-map-editor)

![tedit](https://github.com/TEdit/Terraria-Map-Editor/blob/main/docs/images/te-logo.png)

TEdit - Terraria Map Editor is a stand alone, open source map editor for Terraria. It lets you edit maps just like (almost) paint!

## Important Links

- [TEdit Documentation](https://docs.tedit.dev/)
- [Join us on Discord](https://discord.gg/xHcHd7mfpn)
- [Dev Blog](http://binaryconstruct.com/)

## Download

- [Source](http://github.com/TEdit/Terraria-Map-Editor)
- [Download](https://github.com/TEdit/Terraria-Map-Editor/releases/latest)
- [GitHub Releases](https://github.com/TEdit/Terraria-Map-Editor/releases)
- [Change Log](http://github.com/TEdit/Terraria-Map-Editor/commits/master)

## Languages

Help update TEdit language support on crowdin https://crowdin.com/project/tedit/invite?h=9c3543b1a29200f5f240fc426a928b1b2694868

## Support

Do you enjoy TEdit, and would you like to show your support? Every donation is appreciated and helps keep development going, servers online and ad free. Thank you for considering becoming a patron. [Patreon](https://www.patreon.com/join/BinaryConstruct)

## Fork additions (tModLoader 1.4.4.9 / Port145)

This fork targets **tModLoader 1.4.4.9 (world version 279)** and the **Port145 (1.4.5.8 Backport Meow)** mod.
It adds reading, editing and saving of Port145's seed state stored in the `.twld` sidecar
(`modData` → `Port145/GSeedCoreSystem`: `skyblock` flag and 37 secret seed keys), exposed in the
World Properties panel as a dedicated "Port145 seeds" section.

- Details, mechanism and limitations: [docs/port145-adaptation.md](docs/port145-adaptation.md)
- Change history: [CHANGELOG.md](CHANGELOG.md)
