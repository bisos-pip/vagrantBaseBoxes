#!/usr/bin/env python
# -*- coding: utf-8 -*-

""" #+begin_org
* ~[Summary]~ :: A =CmndSvc= for assembling kvmImages: it builds and checks the BISOS base boxes of kvm guests.
#+end_org """

####+BEGIN: b:py3:cs:file/dblockControls :classification "cs-mu"
""" #+begin_org
* [[elisp:(org-cycle)][| /Control Parameters Of This File/ |]] :: dblk ctrls classifications=cs-mu
#+BEGIN_SRC emacs-lisp
(setq-local b:dblockControls t) ; (setq-local b:dblockControls nil)
(put 'b:dblockControls 'py3:cs:Classification "cs-mu") ; one of cs-mu, cs-u, cs-lib, bpf-lib, pyLibPure
#+END_SRC
#+RESULTS:
: cs-mu
#+end_org """
####+END:

####+BEGIN: b:prog:file/proclamations :outLevel 1
""" #+begin_org
* *[[elisp:(org-cycle)][| Proclamations |]]* :: Libre-Halaal Software --- Part Of BISOS ---  Poly-COMEEGA Format.
** This is Libre-Halaal Software. © Neda Communications, Inc. Subject to AGPL.
** It is part of BISOS (ByStar Internet Services OS)
** Best read and edited  with Blee in Poly-COMEEGA (Polymode Colaborative Org-Mode Enhance Emacs Generalized Authorship)
#+end_org """
####+END:

####+BEGIN: b:prog:file/particulars :authors ("./inserts/authors-mb.org")
""" #+begin_org
* *[[elisp:(org-cycle)][| Particulars |]]* :: This File, Authors, version
** This File: /bisos/git/bxRepos/bisos-pip/vagrantBaseBoxes/py3/bin/kvmImages-assemble.cs
** File True Name: /bisos/git/auth/bxRepos/bisos-pip/vagrantBaseBoxes/py3/bin/kvmImages-assemble.cs
** Authors: Mohsen BANAN, http://mohsen.banan.1.byname.net/contact
#+end_org """
####+END:

####+BEGIN: b:py3:file/particulars-csInfo :status "inUse"
""" #+begin_org
* *[[elisp:(org-cycle)][| Particulars-csInfo |]]*
#+end_org """
if 'csInfo' not in globals(): import typing ; csInfo: typing.Dict[str, typing.Any] = { 'moduleName': ['loadAs'], }
csInfo['version'] = '202612300811'
csInfo['status']  = 'inUse'
csInfo['panel'] = 'kvmImages-assemble-Panel.org'
csInfo['groupingType'] = 'IcmGroupingType-pkged'
csInfo['cmndParts'] = 'IcmCmndParts[common] IcmCmndParts[param]'
####+END:

""" #+begin_org
* [[elisp:(org-cycle)][| ~Description~ |]] :: The assemble of kvmImages-cbs.pcs (bisos.vagrantBaseBoxes kvmImagesInfo has
the facts). cbs_materialize runs fullUpdate here: broClone (bro_vagrantDebianBaseBoxes, cloned when missing),
requirementsCheck (the builder, the kvm capability, vagrant, vagrant-libvirt, packer, free space), isoCurrent
(the current Debian 13 netinst ISO and its checksum, from the release's SHA256SUMS), then each box of
kvmImagesInfo.boxes that the builder's Vagrant does not have yet: its directory copied (symlinks followed) under
/bisos/var/vagrant/builds/bro_vagrantDebianBaseBoxes/..., where vagrantBoxProc.cs -i vagBoxPath_buildAdd runs
packer and vagrant box add, with PKR_VAR_iso_url and PKR_VAR_iso_checksum. Then boxesCheck. When the boxes
are there, guestCreate makes the box a VM: rawBuildGuest.cs -i procGuest on kvmImagesInfo.guestLeaf, a new
numbered instance, booted, reached over ssh, then shut off --- defined, so virt-manager lists it.
Each check prints a last line "kvmImages verify: ok|fail"; fullVerify (the CBM leaf's verifySpec) is
requirementsCheck, boxesCheck and guestCheck (rawBuildGuest.cs -i guestVerify, read only).
boxesRebuild builds and adds every box again (vagrant box add --force), run by hand for a new point release.
Run as the builder (bystar): Vagrant keeps its boxes in each user's ~/.vagrant.d.
** Status: 2.1 built boxes on a box (Mohsen, 2026-12-30); guestCreate (2.2) not yet run on a box.
#+end_org """

####+BEGIN: b:prog:file/orgTopControls :outLevel 1
""" #+begin_org
* [[elisp:(org-cycle)][| Controls |]] :: [[elisp:(delete-other-windows)][(1)]] | [[elisp:(show-all)][Show-All]]  [[elisp:(org-shifttab)][Overview]]  [[elisp:(progn (org-shifttab) (org-content))][Content]] | [[file:Panel.org][Panel]] | [[elisp:(blee:ppmm:org-mode-toggle)][Nat]] | [[elisp:(bx:org:run-me)][Run]] | [[elisp:(bx:org:run-me-eml)][RunEml]] | [[elisp:(progn (save-buffer) (kill-buffer))][S&Q]]  [[elisp:(save-buffer)][Save]]  [[elisp:(kill-buffer)][Quit]] [[elisp:(org-cycle)][| ]]
** /Version Control/ ::  [[elisp:(call-interactively (quote cvs-update))][cvs-update]]  [[elisp:(vc-update)][vc-update]] | [[elisp:(bx:org:agenda:this-file-otherWin)][Agenda-List]]  [[elisp:(bx:org:todo:this-file-otherWin)][ToDo-List]]

#+end_org """
####+END:

####+BEGIN: b:py3:file/workbench :outLevel 1
""" #+begin_org
* [[elisp:(org-cycle)][| Workbench |]] :: [[elisp:(python-check (format "/bisos/venv/py3/bisos3/bin/python -m pyclbr %s" (bx:buf-fname))))][pyclbr]] || [[elisp:(python-check (format "/bisos/venv/py3/bisos3/bin/python -m pydoc ./%s" (bx:buf-fname))))][pydoc]] || [[elisp:(python-check (format "/bisos/pipx/bin/pyflakes %s" (bx:buf-fname)))][pyflakes]] | [[elisp:(python-check (format "/bisos/pipx/bin/pychecker %s" (bx:buf-fname))))][pychecker (executes)]] | [[elisp:(python-check (format "/bisos/pipx/bin/pycodestyle %s" (bx:buf-fname))))][pycodestyle]] | [[elisp:(python-check (format "/bisos/pipx/bin/flake8 %s" (bx:buf-fname))))][flake8]] | [[elisp:(python-check (format "/bisos/pipx/bin/pylint %s" (bx:buf-fname))))][pylint]]  [[elisp:(org-cycle)][| ]]
#+end_org """
####+END:

####+BEGIN: b:py3:cs:framework/imports :basedOn "classification"
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CsFrmWrk   [[elisp:(outline-show-subtree+toggle)][||]] *Imports* =Based on Classification=cs-mu=
#+end_org """
from bisos import b  # noqa: E402
from bisos.b import cs
from bisos.b import b_io
from bisos.common import csParam

import collections
####+END:

import datetime
import getpass
import grp
import os
import pathlib
import re
import shutil
import subprocess
import urllib.request

from bisos.vagrantBaseBoxes import kvmImagesInfo
from bisos.vagrantBaseBoxes import vagBoxPathInfo
from bisos.vagrantBaseBoxes import vagBoxes_csu

""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CsFrmWrk   [[elisp:(outline-show-subtree+toggle)][||]] ~csuList emacs-list Specifications~  [[elisp:(blee:org:code-block/above-run)][ /Eval Below/ ]] [[elisp:(org-cycle)][| ]]
#+BEGIN_SRC emacs-lisp
(setq  b:py:cs:csuList
  (list
   "bisos.b.cs.ro"
   "bisos.csPlayer.bleep"
 ))
#+END_SRC
#+RESULTS:
| bisos.b.cs.ro | bisos.csPlayer.bleep |
#+end_org """

####+BEGIN: b:py3:cs:framework/csuListProc :pyImports t :csuImports t :csuParams t :csmuParams nil
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CsFrmWrk   [[elisp:(outline-show-subtree+toggle)][||]] ~Process CSU List~ with /2/ in csuList pyImports=t csuImports=t csuParams=t
#+end_org """

from bisos.b.cs import ro
from bisos.csPlayer import bleep

csuList = [ 'bisos.b.cs.ro', 'bisos.csPlayer.bleep', ]

g_importedCmndsModules = cs.csuList_importedModules(csuList)

def g_extraParams():
    csParams = cs.param.CmndParamDict()
    cs.csuList_commonParamsSpecify(csuList, csParams)
    cs.argsparseBasedOnCsParams(csParams)

####+END:

####+BEGIN: b:py3:cs:main/exposedSymbols :classes ()
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CsFrmWrk   [[elisp:(outline-show-subtree+toggle)][||]] ~CS Controls and Exposed Symbols List Specification~ with /0/ in Classes List
#+end_org """
####+END:

cs.invOutcomeReportControl(cmnd=True, ro=True)

####+BEGIN: blee:bxPanel:foldingSection :outLevel 0 :sep nil :title "CmndSvcs" :anchor ""  :extraInfo "Command Services Section"
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*     [[elisp:(outline-show-subtree+toggle)][| _CmndSvcs_: |]]  Command Services Section  [[elisp:(org-shifttab)][<)]] E|
#+end_org """
####+END:


####+BEGIN: b:py3:cs:cmnd/classHead :cmndName "examples" :extent "verify" :ro "noCli" :comment "FrameWrk: CS-Main-Examples" :parsMand "" :parsOpt "" :argsMin 0 :argsMax 0 :pyInv ""
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CmndSvc-   [[elisp:(outline-show-subtree+toggle)][||]] <<examples>>  *FrameWrk: CS-Main-Examples*  =verify= ro=noCli   [[elisp:(org-cycle)][| ]]
#+end_org """
class examples(cs.Cmnd):
    cmndParamsMandatory = [ ]
    cmndParamsOptional = [ ]
    cmndArgsLen = {'Min': 0, 'Max': 0,}
    rtInvConstraints = cs.rtInvoker.RtInvoker.new_noRo() # NO RO From CLI

    @cs.track(fnLoc=True, fnEntry=True, fnExit=True)
    def cmnd(self,
             rtInv: cs.RtInvoker,
             cmndOutcome: b.op.Outcome,
    ) -> b.op.Outcome:
        """FrameWrk: CS-Main-Examples"""
        failed = b_io.eh.badOutcome
        callParamsDict = {}
        if self.invocationValidate(rtInv, cmndOutcome, callParamsDict, None).isProblematic():
            return failed(cmndOutcome)
####+END:
        self.cmndDocStr(f""" #+begin_org
***** [[elisp:(org-cycle)][| *CmndDesc:* | ]]  Conventional top level example.
        #+end_org """)

        cs.examples.myName(cs.G.icmMyName(), cs.G.icmMyFullName())
        cs.examples.commonBrief()

        cmnd = cs.examples.cmndEnter
        literal = cs.examples.execInsert

        cs.examples.menuChapter('=Verification=')
        cmnd('requirementsCheck', comment=" # the builder, the kvm capability, vagrant, vagrant-libvirt, packer, space")
        cmnd('isoCurrent', comment=" # the current Debian 13 netinst ISO and its checksum")
        cmnd('boxesCheck', comment=" # every box of kvmImagesInfo.boxes in the builder's Vagrant")
        cmnd('guestCheck', comment=" # the box's guest: the last instance defined, its last reach passed")
        cmnd('fullVerify', comment=" # requirementsCheck, boxesCheck and guestCheck (the CBM leaf's verifySpec)")
        cs.examples.menuChapter('=Build=')
        cmnd('fullUpdate', comment=" # boxesBuild, then guestCreate: what cbs_materialize runs")
        cmnd('broClone', comment=" # clone bro_vagrantDebianBaseBoxes when it is missing")
        cmnd('boxesBuild', comment=" # build and add each box Vagrant does not have; then boxesCheck")
        cmnd('boxesRebuild', comment=" # build and add every box again (a new point release)")
        cmnd('guestCreate', comment=" # a new instance of the guest: create, reach, halt (stays defined)")
        cs.examples.menuChapter('=By Hand=')
        for rel in kvmImagesInfo.boxes:
            literal(f"vagrantBoxProc.cs -i vagBoxPath_obtain {_buildPkr(rel)}")
            literal(f"vagrantBoxProc.cs -i vagBoxPath_run {_buildPkr(rel)}")
        literal("vagrant box list")
        literal(f"{kvmImagesInfo.guestCs} -i guestsPs --guest={kvmImagesInfo.guestLeaf}")
        literal(f"{kvmImagesInfo.guestCs}   # its menu: more steps on the guest (Raw-BISOS, destroy)")
        literal("virsh -c qemu:///system list --all")
        literal(f"vagrantBoxProc.cs --force=True -i vagBoxPath_buildAdd "
                f"{kvmImagesInfo.broRepo}/qemu/debian/13/trixie/amd64/netinst-bios/us.pkr.hcl  # the BIOS fallback")

        return(cmndOutcome)

####+BEGIN: b:py3:cs:cmnd/classHead :cmndName "fullUpdate" :comment "" :extent "verify" :ro "cli" :parsMand "" :parsOpt "" :argsMin 0 :argsMax 0 :pyInv ""
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CmndSvc-   [[elisp:(outline-show-subtree+toggle)][||]] <<fullUpdate>>  =verify= ro=cli   [[elisp:(org-cycle)][| ]]
#+end_org """
class fullUpdate(cs.Cmnd):
    cmndParamsMandatory = [ ]
    cmndParamsOptional = [ ]
    cmndArgsLen = {'Min': 0, 'Max': 0,}

    @cs.track(fnLoc=True, fnEntry=True, fnExit=True)
    def cmnd(self,
             rtInv: cs.RtInvoker,
             cmndOutcome: b.op.Outcome,
    ) -> b.op.Outcome:

        failed = b_io.eh.badOutcome
        callParamsDict = {}
        if self.invocationValidate(rtInv, cmndOutcome, callParamsDict, None).isProblematic():
            return failed(cmndOutcome)
####+END:
        if self.cmndDocStr(f""" #+begin_org
** [[elisp:(org-cycle)][| *CmndDesc:* | ]]  boxesBuild: what cbs_materialize runs.
        #+end_org """): return(cmndOutcome)

        problems = _boxesBuildProblems(rebuild=False)
        if not problems:
            problems = _guestCreateProblems()
        return _verdict(cmndOutcome, problems)

####+BEGIN: b:py3:cs:cmnd/classHead :cmndName "broClone" :comment "" :extent "verify" :ro "cli" :parsMand "" :parsOpt "" :argsMin 0 :argsMax 0 :pyInv ""
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CmndSvc-   [[elisp:(outline-show-subtree+toggle)][||]] <<broClone>>  =verify= ro=cli   [[elisp:(org-cycle)][| ]]
#+end_org """
class broClone(cs.Cmnd):
    cmndParamsMandatory = [ ]
    cmndParamsOptional = [ ]
    cmndArgsLen = {'Min': 0, 'Max': 0,}

    @cs.track(fnLoc=True, fnEntry=True, fnExit=True)
    def cmnd(self,
             rtInv: cs.RtInvoker,
             cmndOutcome: b.op.Outcome,
    ) -> b.op.Outcome:

        failed = b_io.eh.badOutcome
        callParamsDict = {}
        if self.invocationValidate(rtInv, cmndOutcome, callParamsDict, None).isProblematic():
            return failed(cmndOutcome)
####+END:
        if self.cmndDocStr(f""" #+begin_org
** [[elisp:(org-cycle)][| *CmndDesc:* | ]]  Clone bro_vagrantDebianBaseBoxes when it is missing (needed only here).
        #+end_org """): return(cmndOutcome)

        problem = _broClone()
        return _verdict(cmndOutcome, [problem] if problem else [])

####+BEGIN: b:py3:cs:cmnd/classHead :cmndName "boxesBuild" :comment "" :extent "verify" :ro "cli" :parsMand "" :parsOpt "" :argsMin 0 :argsMax 0 :pyInv ""
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CmndSvc-   [[elisp:(outline-show-subtree+toggle)][||]] <<boxesBuild>>  =verify= ro=cli   [[elisp:(org-cycle)][| ]]
#+end_org """
class boxesBuild(cs.Cmnd):
    cmndParamsMandatory = [ ]
    cmndParamsOptional = [ ]
    cmndArgsLen = {'Min': 0, 'Max': 0,}

    @cs.track(fnLoc=True, fnEntry=True, fnExit=True)
    def cmnd(self,
             rtInv: cs.RtInvoker,
             cmndOutcome: b.op.Outcome,
    ) -> b.op.Outcome:

        failed = b_io.eh.badOutcome
        callParamsDict = {}
        if self.invocationValidate(rtInv, cmndOutcome, callParamsDict, None).isProblematic():
            return failed(cmndOutcome)
####+END:
        if self.cmndDocStr(f""" #+begin_org
** [[elisp:(org-cycle)][| *CmndDesc:* | ]]  broClone, refuse on any requirement problem, isoCurrent; build and add each box the builder's Vagrant does not have; then boxesCheck.
        #+end_org """): return(cmndOutcome)

        return _verdict(cmndOutcome, _boxesBuildProblems(rebuild=False))

####+BEGIN: b:py3:cs:cmnd/classHead :cmndName "boxesRebuild" :comment "" :extent "verify" :ro "cli" :parsMand "" :parsOpt "" :argsMin 0 :argsMax 0 :pyInv ""
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CmndSvc-   [[elisp:(outline-show-subtree+toggle)][||]] <<boxesRebuild>>  =verify= ro=cli   [[elisp:(org-cycle)][| ]]
#+end_org """
class boxesRebuild(cs.Cmnd):
    cmndParamsMandatory = [ ]
    cmndParamsOptional = [ ]
    cmndArgsLen = {'Min': 0, 'Max': 0,}

    @cs.track(fnLoc=True, fnEntry=True, fnExit=True)
    def cmnd(self,
             rtInv: cs.RtInvoker,
             cmndOutcome: b.op.Outcome,
    ) -> b.op.Outcome:

        failed = b_io.eh.badOutcome
        callParamsDict = {}
        if self.invocationValidate(rtInv, cmndOutcome, callParamsDict, None).isProblematic():
            return failed(cmndOutcome)
####+END:
        if self.cmndDocStr(f""" #+begin_org
** [[elisp:(org-cycle)][| *CmndDesc:* | ]]  boxesBuild for every box, present or not (vagrant box add --force).
        #+end_org """): return(cmndOutcome)

        problems = _boxesBuildProblems(rebuild=True)
        _poolVolumeWarn()
        return _verdict(cmndOutcome, problems)

####+BEGIN: b:py3:cs:cmnd/classHead :cmndName "requirementsCheck" :comment "" :extent "verify" :ro "cli" :parsMand "" :parsOpt "" :argsMin 0 :argsMax 0 :pyInv ""
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CmndSvc-   [[elisp:(outline-show-subtree+toggle)][||]] <<requirementsCheck>>  =verify= ro=cli   [[elisp:(org-cycle)][| ]]
#+end_org """
class requirementsCheck(cs.Cmnd):
    cmndParamsMandatory = [ ]
    cmndParamsOptional = [ ]
    cmndArgsLen = {'Min': 0, 'Max': 0,}

    @cs.track(fnLoc=True, fnEntry=True, fnExit=True)
    def cmnd(self,
             rtInv: cs.RtInvoker,
             cmndOutcome: b.op.Outcome,
    ) -> b.op.Outcome:

        failed = b_io.eh.badOutcome
        callParamsDict = {}
        if self.invocationValidate(rtInv, cmndOutcome, callParamsDict, None).isProblematic():
            return failed(cmndOutcome)
####+END:
        if self.cmndDocStr(f""" #+begin_org
** [[elisp:(org-cycle)][| *CmndDesc:* | ]]  The builder, the kvm capability, vagrant, vagrant-libvirt, packer, bro_vagrantDebianBaseBoxes, free space.
        #+end_org """): return(cmndOutcome)

        return _verdict(cmndOutcome, _requirementsProblems())

####+BEGIN: b:py3:cs:cmnd/classHead :cmndName "isoCurrent" :comment "" :extent "verify" :ro "cli" :parsMand "" :parsOpt "" :argsMin 0 :argsMax 0 :pyInv ""
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CmndSvc-   [[elisp:(outline-show-subtree+toggle)][||]] <<isoCurrent>>  =verify= ro=cli   [[elisp:(org-cycle)][| ]]
#+end_org """
class isoCurrent(cs.Cmnd):
    cmndParamsMandatory = [ ]
    cmndParamsOptional = [ ]
    cmndArgsLen = {'Min': 0, 'Max': 0,}

    @cs.track(fnLoc=True, fnEntry=True, fnExit=True)
    def cmnd(self,
             rtInv: cs.RtInvoker,
             cmndOutcome: b.op.Outcome,
    ) -> b.op.Outcome:

        failed = b_io.eh.badOutcome
        callParamsDict = {}
        if self.invocationValidate(rtInv, cmndOutcome, callParamsDict, None).isProblematic():
            return failed(cmndOutcome)
####+END:
        if self.cmndDocStr(f""" #+begin_org
** [[elisp:(org-cycle)][| *CmndDesc:* | ]]  The current Debian 13 netinst ISO and its checksum, from the release's SHA256SUMS.
        #+end_org """): return(cmndOutcome)

        try:
            url, checksum = _isoCurrent()
        except Exception as e:
            return _verdict(cmndOutcome, [f"ISO: {e}"])
        print(f"{'iso_url':16} {url}")
        print(f"{'iso_checksum':16} {checksum}")
        return cmndOutcome.set(opError=b.op.OpError.Success, opResults=url)

####+BEGIN: b:py3:cs:cmnd/classHead :cmndName "boxesCheck" :comment "" :extent "verify" :ro "cli" :parsMand "" :parsOpt "" :argsMin 0 :argsMax 0 :pyInv ""
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CmndSvc-   [[elisp:(outline-show-subtree+toggle)][||]] <<boxesCheck>>  =verify= ro=cli   [[elisp:(org-cycle)][| ]]
#+end_org """
class boxesCheck(cs.Cmnd):
    cmndParamsMandatory = [ ]
    cmndParamsOptional = [ ]
    cmndArgsLen = {'Min': 0, 'Max': 0,}

    @cs.track(fnLoc=True, fnEntry=True, fnExit=True)
    def cmnd(self,
             rtInv: cs.RtInvoker,
             cmndOutcome: b.op.Outcome,
    ) -> b.op.Outcome:

        failed = b_io.eh.badOutcome
        callParamsDict = {}
        if self.invocationValidate(rtInv, cmndOutcome, callParamsDict, None).isProblematic():
            return failed(cmndOutcome)
####+END:
        if self.cmndDocStr(f""" #+begin_org
** [[elisp:(org-cycle)][| *CmndDesc:* | ]]  Every box of kvmImagesInfo.boxes is in the builder's Vagrant.
        #+end_org """): return(cmndOutcome)

        return _verdict(cmndOutcome, _boxesProblems())

####+BEGIN: b:py3:cs:cmnd/classHead :cmndName "guestCreate" :comment "" :extent "verify" :ro "cli" :parsMand "" :parsOpt "" :argsMin 0 :argsMax 0 :pyInv ""
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CmndSvc-   [[elisp:(outline-show-subtree+toggle)][||]] <<guestCreate>>  =verify= ro=cli   [[elisp:(org-cycle)][| ]]
#+end_org """
class guestCreate(cs.Cmnd):
    cmndParamsMandatory = [ ]
    cmndParamsOptional = [ ]
    cmndArgsLen = {'Min': 0, 'Max': 0,}

    @cs.track(fnLoc=True, fnEntry=True, fnExit=True)
    def cmnd(self,
             rtInv: cs.RtInvoker,
             cmndOutcome: b.op.Outcome,
    ) -> b.op.Outcome:

        failed = b_io.eh.badOutcome
        callParamsDict = {}
        if self.invocationValidate(rtInv, cmndOutcome, callParamsDict, None).isProblematic():
            return failed(cmndOutcome)
####+END:
        self.cmndDocStr(f""" #+begin_org
** [[elisp:(org-cycle)][| *CmndDesc:* | ]]  A new numbered instance of kvmImagesInfo.guestLeaf: kvmImagesInfo.guestSteps
        (create, reach, halt) by rawBuildGuest.cs; then guestCheck's verdict.
        #+end_org """)

        return _verdict(cmndOutcome, _guestCreateProblems())

####+BEGIN: b:py3:cs:cmnd/classHead :cmndName "guestCheck" :comment "" :extent "verify" :ro "cli" :parsMand "" :parsOpt "" :argsMin 0 :argsMax 0 :pyInv ""
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CmndSvc-   [[elisp:(outline-show-subtree+toggle)][||]] <<guestCheck>>  =verify= ro=cli   [[elisp:(org-cycle)][| ]]
#+end_org """
class guestCheck(cs.Cmnd):
    cmndParamsMandatory = [ ]
    cmndParamsOptional = [ ]
    cmndArgsLen = {'Min': 0, 'Max': 0,}

    @cs.track(fnLoc=True, fnEntry=True, fnExit=True)
    def cmnd(self,
             rtInv: cs.RtInvoker,
             cmndOutcome: b.op.Outcome,
    ) -> b.op.Outcome:

        failed = b_io.eh.badOutcome
        callParamsDict = {}
        if self.invocationValidate(rtInv, cmndOutcome, callParamsDict, None).isProblematic():
            return failed(cmndOutcome)
####+END:
        self.cmndDocStr(f""" #+begin_org
** [[elisp:(org-cycle)][| *CmndDesc:* | ]]  Read only: rawBuildGuest.cs -i guestVerify on kvmImagesInfo.guestLeaf.
        #+end_org """)

        return _verdict(cmndOutcome, _guestProblems())

####+BEGIN: b:py3:cs:cmnd/classHead :cmndName "fullVerify" :comment "" :extent "verify" :ro "cli" :parsMand "" :parsOpt "" :argsMin 0 :argsMax 0 :pyInv ""
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CmndSvc-   [[elisp:(outline-show-subtree+toggle)][||]] <<fullVerify>>  =verify= ro=cli   [[elisp:(org-cycle)][| ]]
#+end_org """
class fullVerify(cs.Cmnd):
    cmndParamsMandatory = [ ]
    cmndParamsOptional = [ ]
    cmndArgsLen = {'Min': 0, 'Max': 0,}

    @cs.track(fnLoc=True, fnEntry=True, fnExit=True)
    def cmnd(self,
             rtInv: cs.RtInvoker,
             cmndOutcome: b.op.Outcome,
    ) -> b.op.Outcome:

        failed = b_io.eh.badOutcome
        callParamsDict = {}
        if self.invocationValidate(rtInv, cmndOutcome, callParamsDict, None).isProblematic():
            return failed(cmndOutcome)
####+END:
        if self.cmndDocStr(f""" #+begin_org
** [[elisp:(org-cycle)][| *CmndDesc:* | ]]  requirementsCheck and boxesCheck: the CBM leaf's verifySpec.
        #+end_org """): return(cmndOutcome)

        return _verdict(cmndOutcome, _requirementsProblems() + _boxesProblems() + _guestProblems())


####+BEGIN: bx:cs:py3:section :title "Support Functions"
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  /Section/    [[elisp:(outline-show-subtree+toggle)][||]] *Support Functions*  [[elisp:(org-cycle)][| ]]
#+end_org """
####+END:

def _broPkr(rel: str) -> pathlib.Path:
    """The packer file in the clone."""
    return pathlib.Path(kvmImagesInfo.broRepo) / rel


def _buildPkr(rel: str) -> pathlib.Path:
    """The packer file in the build copy: the same last parts, which vagBoxPathInfo reads (creator, provider, ...)."""
    return pathlib.Path(kvmImagesInfo.buildsBase) / pathlib.Path(kvmImagesInfo.broRepo).name / rel


def _boxName(rel: str) -> str | None:
    """bx/debian-13.trixie-amd64/netinst/us, as vagrantBoxProc.cs adds it; None when the clone lacks rel."""
    if vagBoxPathInfo.vagBoxPathExtractInfo(_broPkr(rel)) is None:
        return None
    return vagBoxes_csu.boxNameFromInfo()


def _run(argv: list[str]) -> tuple[int, str]:
    try:
        p = subprocess.run(argv, capture_output=True, text=True, timeout=120, check=False)
    except (OSError, subprocess.TimeoutExpired) as e:
        return (-1, str(e))
    return (p.returncode, p.stdout + p.stderr)


def _vagrantBoxes() -> dict[str, str] | None:
    """The builder's Vagrant boxes, name -> (provider, version, ...); None when vagrant cannot list them."""
    rc, out = _run(["vagrant", "box", "list"])
    if rc != 0:
        return None
    boxes = {}
    for line in out.splitlines():
        if " (" in line:
            name, rest = line.split(" (", 1)
            boxes[name.strip()] = "(" + rest
    return boxes


def _freeGiB(store: str) -> tuple[pathlib.Path, float]:
    """Free GiB where the store is, or would be (its nearest existing ancestor)."""
    path = pathlib.Path(store)
    while not path.exists():
        path = path.parent
    return (path, shutil.disk_usage(path).free / 2**30)


def _broClone() -> str | None:
    """Clone bro_vagrantDebianBaseBoxes when it is missing; a problem, or None."""
    bro = pathlib.Path(kvmImagesInfo.broRepo)
    if (bro / ".git").exists():
        print(f"{'bro':16} {bro}")
        return None
    print(f"{'bro':16} missing: git clone {kvmImagesInfo.broRemote} {bro}")
    rc, out = _run(["git", "clone", "--quiet", kvmImagesInfo.broRemote, str(bro)])
    if rc != 0:
        print(out)
        return f"git clone of {kvmImagesInfo.broRemote} failed"
    return None


def _requirementsProblems() -> list[str]:
    problems = []
    user = getpass.getuser()
    builder = kvmImagesInfo.builder
    print(f"{'builder':16} {user}" + ("" if user == builder else f"  NOT {builder}"))
    if user != builder:
        problems.append(f"run as {builder}, not {user}")
    groups = {grp.getgrgid(gid).gr_name for gid in os.getgroups()}
    for group in ("kvm", "libvirt"):
        print(f"{'group ' + group:16} {'yes' if group in groups else 'NO (the kvm capability; then a new login)'}")
        if group not in groups:
            problems.append(f"{user} not in group {group}")
    for path, what in kvmImagesInfo.kvmNeeds:
        there = os.path.exists(path)
        print(f"{path:32} {'present' if there else 'MISSING'}: {what}")
        if not there:
            problems.append(f"{path} missing (the kvm capability)")
    if os.path.exists("/dev/kvm") and not os.access("/dev/kvm", os.R_OK | os.W_OK):
        problems.append("/dev/kvm not usable")
    for program in ("vagrant", "packer"):
        where = shutil.which(program)
        print(f"{program:16} {where or 'MISSING (vagrantBaseBoxes-sbom.pcs)'}")
        if where is None:
            problems.append(f"{program} missing")
    if shutil.which("vagrant"):
        rc, out = _run(["vagrant", "plugin", "list"])
        line = next((l for l in out.splitlines() if l.startswith("vagrant-libvirt")), None)
        print(f"{'vagrant-libvirt':16} {line or 'MISSING (vagrantBaseBoxes-sbom.pcs)'}")
        if line is None:
            problems.append("vagrant-libvirt missing")
    for rel in kvmImagesInfo.boxes:
        pkr = _broPkr(rel)
        print(f"{'box':16} {pkr if pkr.exists() else 'MISSING ' + str(pkr)}")
        if not pkr.exists():
            problems.append(f"bro_vagrantDebianBaseBoxes {rel}")
    where, free = _freeGiB(kvmImagesInfo.buildsBase)
    print(f"{'builds':16} {where}: {free:.1f} GiB free (minimum {kvmImagesInfo.minFreeGiB})")
    if free < kvmImagesInfo.minFreeGiB:
        problems.append(f"builds: {free:.1f} GiB free, below {kvmImagesInfo.minFreeGiB}")
    return problems


def _isoCurrent() -> tuple[str, str]:
    """(iso_url, "sha256:<sum>") of the current Debian 13 netinst ISO."""
    sumsUrl = kvmImagesInfo.isoIndex + "SHA256SUMS"
    with urllib.request.urlopen(sumsUrl, timeout=30) as response:
        sums = response.read().decode()
    for line in sums.splitlines():
        parts = line.split()
        if len(parts) == 2 and re.fullmatch(kvmImagesInfo.isoPattern, parts[1]):
            return (kvmImagesInfo.isoIndex + parts[1], "sha256:" + parts[0])
    raise ValueError(f"no {kvmImagesInfo.isoPattern} in {sumsUrl}")


def _boxBuild(rel: str, iso: tuple[str, str]) -> None:
    """Copy the box's directory (symlinks followed) into its build directory, then build and add it there."""
    src = _broPkr(rel).parent
    dst = _buildPkr(rel).parent
    dst.mkdir(parents=True, exist_ok=True)
    for each in sorted(src.iterdir()):
        if each.is_file() and each.name != ".log" and not each.name.endswith((".box", ".box.add.json")):
            shutil.copy(each, dst / each.name)
    env = dict(os.environ, PKR_VAR_iso_url=iso[0], PKR_VAR_iso_checksum=iso[1])
    command = ["vagrantBoxProc.cs", "--force=True", "-i", "vagBoxPath_buildAdd", str(_buildPkr(rel))]
    print(f"( cd {dst} && PKR_VAR_iso_url={iso[0]} {' '.join(command)} )", flush=True)
    subprocess.run(command, cwd=dst, env=env, check=False)


def _boxesBuildProblems(rebuild: bool) -> list[str]:
    """broClone; refuse on any requirement problem; then build what is missing (or all); the problems are boxesCheck's."""
    problem = _broClone()
    if problem:
        return [problem]
    problems = _requirementsProblems()
    if problems:
        return problems
    try:
        iso = _isoCurrent()
    except Exception as e:
        return [f"ISO: {e}"]
    print(f"{'iso':16} {iso[0]}")
    present = _vagrantBoxes() or {}
    for rel in kvmImagesInfo.boxes:
        name = _boxName(rel)
        if name in present and not rebuild:
            print(f"{name}: in Vagrant {present[name]}, not rebuilt")
            continue
        _boxBuild(rel, iso)
    return _boxesProblems()


def _boxesProblems() -> list[str]:
    problems = []
    present = _vagrantBoxes()
    if present is None:
        return ["vagrant box list failed"]
    for rel in kvmImagesInfo.boxes:
        name = _boxName(rel)
        if name is None:
            print(f"{rel:48} not in bro_vagrantDebianBaseBoxes")
            problems.append(f"{rel} missing")
            continue
        print(f"{name:48} {present.get(name, 'NOT in Vagrant')}")
        if name not in present:
            problems.append(f"{name} not added")
    return problems


def _guestCreateProblems() -> list[str]:
    """A new instance of the guest leaf (guestSteps), shown as it runs; then guestCheck's problems. rawBuildGuest.cs
    exits 0 even when a step fails (a PyCS command does), so the verdict is guestVerify's, from the evidence."""
    if not os.access(kvmImagesInfo.guestCs, os.X_OK):
        return [f"{kvmImagesInfo.guestCs} missing (the bisos/raw clone)"]
    command = [kvmImagesInfo.guestCs, "-i", "procGuest", f"--guest={kvmImagesInfo.guestLeaf}",
               f"--steps={kvmImagesInfo.guestSteps!r}"]
    print(" ".join(command[:4]) + f" --steps=\"{kvmImagesInfo.guestSteps!r}\"", flush=True)
    subprocess.run(command, check=False)
    return _guestProblems()


def _guestProblems() -> list[str]:
    """rawBuildGuest.cs -i guestVerify (read only): its lines, and a problem unless its last line is ok."""
    if not os.access(kvmImagesInfo.guestCs, os.X_OK):
        print(f"{'guest':16} {kvmImagesInfo.guestCs} MISSING")
        return [f"{kvmImagesInfo.guestCs} missing (the bisos/raw clone)"]
    rc, out = _run([kvmImagesInfo.guestCs, "-i", "guestVerify", f"--guest={kvmImagesInfo.guestLeaf}"])
    lines = [line for line in out.splitlines() if re.match(r"(box|instance|last reach)\b|guest verify:", line)]
    for line in lines:
        print(f"{'guest':16} {line}")
    verdict = next((line for line in reversed(lines) if line.startswith("guest verify:")), None)
    if verdict != "guest verify: ok":
        return [verdict or "guest: no verdict from guestVerify"]
    return []


def _poolVolumeWarn() -> None:
    """vagrant-libvirt copies a box into the libvirt pool once per name and version, and reuses that copy. The
    version is the day of the build (vagBoxes_csu): after a rebuild on the day of an earlier one, new instances
    would boot the earlier image until that volume is deleted --- which the instances still on it need."""
    version = datetime.date.today().strftime("%Y%m%d")
    rc, out = _run(["virsh", "-c", "qemu:///system", "vol-list", "default"])
    if rc != 0:
        return
    for rel in kvmImagesInfo.boxes:
        name = _boxName(rel)
        if name is None:
            continue
        prefix = name.replace("/", "-VAGRANTSLASH-") + "_vagrant_box_image_" + version
        for line in out.splitlines():
            volume = line.split()[0] if line.split() else ""
            if volume.startswith(prefix):
                print(f"WARNING: {volume} is vagrant-libvirt's copy of the box built earlier today: new instances"
                      f" boot it, not this build. Destroy the instances on it, then:"
                      f" virsh -c qemu:///system vol-delete --pool default {volume}")


def _verdict(cmndOutcome: b.op.Outcome, problems: list[str]) -> b.op.Outcome:
    """The last line, read by cbm_verify: kvmImages verify: ok|fail."""
    if problems:
        b_io.eh.problem_usageError(f"kvmImages is NOT complete: {problems}")
        print(f"kvmImages verify: fail, {len(problems)} problem(s): {', '.join(problems)}")
        return b_io.eh.badOutcome(cmndOutcome)
    print("kvmImages verify: ok")
    return cmndOutcome

####+BEGIN: blee:bxPanel:foldingSection :outLevel 0 :sep nil :title "Main" :anchor ""  :extraInfo "Framework DBlock"
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*     [[elisp:(outline-show-subtree+toggle)][| _Main_: |]]  Framework DBlock  [[elisp:(org-shifttab)][<)]] E|
#+end_org """
####+END:

####+BEGIN: b:py3:cs:framework/main :csInfo "csInfo" :noCmndEntry "examples" :extraParamsHook "g_extraParams" :importedCmndsModules "g_importedCmndsModules"
""" #+begin_org
*  _[[elisp:(blee:menu-sel:outline:popupMenu)][±]]_ _[[elisp:(blee:menu-sel:navigation:popupMenu)][Ξ]]_ [[elisp:(outline-show-branches+toggle)][|=]] [[elisp:(bx:orgm:indirectBufOther)][|>]] *[[elisp:(blee:ppmm:org-mode-toggle)][|N]]*  CsFrmWrk   [[elisp:(outline-show-subtree+toggle)][||]] =g_csMain= (csInfo, _examples_, g_extraParams, g_importedCmndsModules)
#+end_org """

if __name__ == '__main__':
    cs.main.g_csMain(
        csInfo=csInfo,
        noCmndEntry=examples,  # specify a Cmnd name
        extraParamsHook=g_extraParams,
        ignoreUnknownParams=False,  # True is for Uploaded Modules
        importedCmndsModules=g_importedCmndsModules,
    )

####+END:

####+BEGIN: b:py3:cs:framework/endOfFile :basedOn "classification"
""" #+begin_org
* [[elisp:(org-cycle)][| *End-Of-Editable-Text* |]] :: emacs and org variables and control parameters
#+end_org """

#+STARTUP: showall

### local variables:
### no-byte-compile: t
### end:
####+END:
