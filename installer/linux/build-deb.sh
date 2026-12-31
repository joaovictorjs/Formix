#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd "${SCRIPT_DIR}/../.." && pwd)"

APP_VERSION="${APP_VERSION:?APP_VERSION must be set}"
PUBLISH_DIR="${PUBLISH_DIR:?PUBLISH_DIR must be set}"
OUTPUT_DIR="${OUTPUT_DIR:-dist/linux}"
DEB_ARCH="${DEB_ARCH:-amd64}"
ASSET_ARCH="${ASSET_ARCH:-x64}"
ICON_PATH="${ICON_PATH:-${REPO_ROOT}/src/Assets/formix.svg}"

if [[ ! -d "${PUBLISH_DIR}" ]]; then
  echo "Publish directory not found: ${PUBLISH_DIR}" >&2
  exit 1
fi

if [[ ! -f "${ICON_PATH}" ]]; then
  echo "Icon file not found: ${ICON_PATH}" >&2
  exit 1
fi

# Convert SemVer pre-release hyphen (e.g. 1.1.0-dev.1) to Debian tilde (1.1.0~dev.1)
# so that 1.1.0 is ordered newer than 1.1.0~dev.1.
DEB_VERSION="${APP_VERSION//-/\~}"

STAGING_DIR="$(mktemp -d)"
trap 'rm -rf "${STAGING_DIR}"' EXIT

PKG_ROOT="${STAGING_DIR}/formix"

install -d -m 0755 \
  "${PKG_ROOT}/DEBIAN" \
  "${PKG_ROOT}/opt/formix" \
  "${PKG_ROOT}/usr/bin" \
  "${PKG_ROOT}/usr/share/applications" \
  "${PKG_ROOT}/usr/share/mime/packages" \
  "${PKG_ROOT}/usr/share/icons/hicolor/scalable/apps" \
  "${PKG_ROOT}/usr/share/icons/hicolor/scalable/mimetypes"

cp -a "${PUBLISH_DIR}/." "${PKG_ROOT}/opt/formix/"
chmod 0755 "${PKG_ROOT}/opt/formix/Formix"

ln -s /opt/formix/Formix "${PKG_ROOT}/usr/bin/formix"

install -m 0644 "${SCRIPT_DIR}/formix.desktop" "${PKG_ROOT}/usr/share/applications/formix.desktop"
install -m 0644 "${SCRIPT_DIR}/formix.xml" "${PKG_ROOT}/usr/share/mime/packages/formix.xml"
install -m 0644 "${ICON_PATH}" "${PKG_ROOT}/usr/share/icons/hicolor/scalable/apps/formix.svg"
install -m 0644 "${ICON_PATH}" "${PKG_ROOT}/usr/share/icons/hicolor/scalable/mimetypes/application-x-formix.svg"

install -m 0755 "${SCRIPT_DIR}/postinst" "${PKG_ROOT}/DEBIAN/postinst"
install -m 0755 "${SCRIPT_DIR}/postrm" "${PKG_ROOT}/DEBIAN/postrm"

INSTALLED_SIZE="$(du -sk "${PKG_ROOT}/opt" "${PKG_ROOT}/usr" | awk '{sum += $1} END {print sum}')"

cat > "${PKG_ROOT}/DEBIAN/control" <<EOF
Package: formix
Version: ${DEB_VERSION}
Section: utils
Priority: optional
Architecture: ${DEB_ARCH}
Maintainer: Formix
Depends: libx11-6, libice6, libsm6, libfontconfig1
Installed-Size: ${INSTALLED_SIZE}
Description: Formix
 Formix desktop application with .formix file association.
EOF

mkdir -p "${OUTPUT_DIR}"
OUTPUT_DEB="${OUTPUT_DIR}/Formix-${APP_VERSION}-linux-${ASSET_ARCH}.deb"

dpkg-deb --build --root-owner-group "${PKG_ROOT}" "${OUTPUT_DEB}"
echo "Built Debian package: ${OUTPUT_DEB}"
