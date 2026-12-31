# -*- coding: utf-8 -*-

""" #+begin_org
* ~[Summary]~ :: The facts of kvmImages: the BISOS base boxes of kvm guests, built on a box.
#+end_org """

""" #+begin_org
* kvmImages is what containerImages (bisos.dockerProc) is for containers, for kvm guests: the Vagrant base boxes
  of bro_vagrantDebianBaseBoxes, built with packer and added to the builder's Vagrant, so that guests
  (rawBuildGuest.cs; sited ones sysCharGuestMaterialize.sh) find them. Planted as the CBM leaf
  sys/cbm/platform/virt/induct/kvmImages (bro_rawBisos), after virt/sysd/kvm (bisos.kvm), whose libvirt,
  qemu and ovmf it needs.
** platformModels: those of bisos.kvm, =pure= and =host.kvm=: a box, never a guest (nested
   virtualization) nor a container.
** builder: bystar (Mohsen, 2026-12-30). Vagrant keeps its boxes in each user's ~/.vagrant.d, and guests
   are brought up (vagrant up) by bystar, as the one build of 2025 was done: the builder is that account.
** broRepo, broRemote: the box specifications. The assemble clones the repo when it is missing; it is
   needed only there (Mohsen, 2026-12-30), so it is not in the platform's clone list.
** boxes: the packer files built, relative to broRepo. UEFI netinst/us only (Mohsen, 2026-12-30): the box
   guests use, bx/debian-13.trixie-amd64/netinst/us. netinst-bios/us stays in the repo, built by hand
   (vagrantBoxProc.cs -i vagBoxPath_buildAdd) as a fallback.
** buildsBase: where each box is built, from a copy of its directory: packer writes output-*, packer_cache
   (the ISO, kept between builds) and the .box into its working directory, which is not the clone.
** isoIndex, isoPattern: the current Debian 13 netinst ISO and its checksum, read from the release's
   SHA256SUMS at build time and given to packer as PKR_VAR_iso_url and PKR_VAR_iso_checksum. The templates'
   defaults are for hand builds; a point release needs no edit of the repo.
** minFreeGiB: free space for a build (the ISO, a 24 GiB qcow2 that is sparse, and the .box).
** guestCs, guestLeaf, guestSteps: after a build, the box is made a VM (Mohsen, 2026-12-31): a new numbered
   instance of a guest leaf (a public bro_), booted, reached over ssh, then shut off; it stays defined, so
   virt-manager lists it. That boot is the regression tree's check of the image. rawBuildGuest.cs is
   bisos/raw's (its AI-WorkPlan.org 3.6), named by path: /bisos/core/raw/rebuild is on PATH only in a
   BISOS interactive shell (bsip4 ocp-general.sh). Instances are all kept.
** Pure Python: no imports.
#+end_org """

platformModels = ["pure", "host.kvm"]

builder = "bystar"

broRepo = "/bisos/git/bxRepos/bxObjects/bro_vagrantDebianBaseBoxes"
broRemote = "https://github.com/bxObjects/bro_vagrantDebianBaseBoxes.git"

boxes = [
    "qemu/debian/13/trixie/amd64/netinst/us.pkr.hcl",
]

buildsBase = "/bisos/var/vagrant/builds"

isoIndex = "https://cdimage.debian.org/cdimage/release/current/amd64/iso-cd/"
isoPattern = r"debian-13\.[0-9]+\.[0-9]+-amd64-netinst\.iso"

minFreeGiB = 30

guestCs = "/bisos/core/raw/rebuild/rawBuildGuest.cs"
guestLeaf = "/bisos/git/bxRepos/bxObjects/bro_rawBisos/bro_sysChar_guest_freshDebian13"
guestSteps = ["create", "reach", "halt"]

# What the kvm capability (virt/sysd/kvm) brings, checked before a build: (path, what)
kvmNeeds = [
    ("/dev/kvm", "the kvm module: packer's accelerator"),
    ("/usr/share/OVMF/OVMF_CODE_4M.fd", "ovmf: UEFI firmware for packer's VM (the template's efi_firmware_code)"),
    ("/usr/share/OVMF/OVMF_VARS_4M.fd", "ovmf: its variables (the template's efi_firmware_vars)"),
    ("/usr/share/ovmf/OVMF.fd", "ovmf: the loader of the box's Vagrantfile"),
]
