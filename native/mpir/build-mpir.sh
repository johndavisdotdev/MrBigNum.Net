#!/usr/bin/env bash
set -euo pipefail

rid=$1
repository_url=$2
commit=$3
source_dir=$4
build_root=$5
out_dir=$6
staged_library=$7
parallelism=${8:-2}

case "$rid" in
  osx-arm64|osx-x64) shared_ext=dylib ;;
  linux-x64|linux-arm64) shared_ext=so ;;
  *) echo "Unsupported Unix RID: $rid" >&2; exit 1 ;;
esac

if [ ! -d "$source_dir/.git" ]; then
  rm -rf "$source_dir"
  git clone --no-tags --depth 1 "$repository_url" "$source_dir"
fi

git -C "$source_dir" fetch --no-tags --depth 1 origin "$commit"
git -C "$source_dir" checkout --detach "$commit"
git -C "$source_dir" reset --hard "$commit"
git -C "$source_dir" clean -xdf
rm -f "$source_dir/config.h" "$source_dir/gmp-mparam.h" "$source_dir/mpir.h" "$source_dir/gmp.h"
chmod +x \
  "$source_dir/configure" \
  "$source_dir/config.guess" \
  "$source_dir/config.sub" \
  "$source_dir/install-sh" \
  "$source_dir/missing" \
  "$source_dir/mkinstalldirs" \
  "$source_dir/mpn/m4-ccas" 2>/dev/null || true

work_dir="$build_root/work/$rid"
rm -rf "$work_dir"
mkdir -p "$work_dir" "$out_dir"

configure_flags=(
  --enable-cxx
  --disable-static
  --enable-shared
  --with-pic
  --prefix="$out_dir"
  --libdir="$out_dir"
  --includedir="$out_dir/include/mpir"
)

if command -v yasm >/dev/null 2>&1; then
  configure_flags+=(--with-yasm="$(command -v yasm)")
elif [[ "$rid" == *arm64 ]]; then
  dummy_yasm="$build_root/dummy-yasm-for-generic-arm64.sh"
  cat > "$dummy_yasm" <<'SH'
#!/usr/bin/env sh
echo "yasm should not be used by MPIR generic arm64 builds" >&2
exit 1
SH
  chmod +x "$dummy_yasm"
  configure_flags+=(--with-yasm="$dummy_yasm")
else
  echo "MPIR Unix x64 builds require yasm on PATH." >&2
  exit 127
fi

(
  cd "$work_dir"
  export CC="${CC:-cc -std=gnu89 -Wno-error=implicit-function-declaration -Wno-error=implicit-int}"
  if [[ "$rid" == *arm64 ]]; then
    export MPN_PATH="${MPN_PATH:-generic}"
  fi
  sh "$source_dir/configure" "${configure_flags[@]}"
  make -j"$parallelism"
  make install
)

if [ -L "$out_dir/$staged_library" ]; then
  cp -Lf "$out_dir/$staged_library" "$out_dir/$staged_library.real"
  mv "$out_dir/$staged_library.real" "$out_dir/$staged_library"
fi

rm -f "$out_dir/libmpir.a" "$out_dir/libmpir.la" "$out_dir/libmpirxx.a" "$out_dir/libmpirxx.la"

license_dir="$out_dir/licenses/mpir"
mkdir -p "$license_dir"
cp -f "$source_dir/LICENSE" "$source_dir/COPYING" "$source_dir/COPYING.LIB" "$license_dir/"

smoke_source="$work_dir/mpir_smoke.c"
cat > "$smoke_source" <<'C'
#include <stdio.h>
#include "mpir.h"

int main(void) {
  mpz_t value;
  mpz_init_set_ui(value, 42);
  if (mpz_get_ui(value) != 42) return 2;
  if (mpir_version == 0 || mpir_version[0] == '\0') return 3;
  puts(mpir_version);
  mpz_clear(value);
  return 0;
}
C

cc -I"$out_dir/include/mpir" "$smoke_source" -L"$out_dir" -lmpir -Wl,-rpath,"$out_dir" -o "$work_dir/mpir_smoke"
"$work_dir/mpir_smoke"

(
  cd "$out_dir"
  if command -v sha256sum >/dev/null 2>&1; then
    sha256sum "$staged_library"
  else
    shasum -a 256 "$staged_library"
  fi | tee "$staged_library.sha256"
)

echo "Built $staged_library for $rid from $repository_url@$commit"