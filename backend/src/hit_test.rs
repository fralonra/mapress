use mapress_cartographer::hit_test::{self, HitTestMarkFlag};
use mapress_core::{layer::LayerId, vector::mark::MarkId};

use crate::primitive::Rect;

#[derive(uniffi::Record)]
pub struct HitTestOptions {
    layers: Option<Vec<LayerId>>,
    types: u8,
}

impl From<HitTestOptions> for hit_test::HitTestOptions {
    fn from(value: HitTestOptions) -> Self {
        hit_test::HitTestOptions {
            layers: value.layers,
            types: HitTestMarkFlag::flags_from_bits(value.types).unwrap_or_default(),
        }
    }
}

#[derive(uniffi::Record)]
pub struct HitTestResult {
    mark: MarkId,
    bounds: Rect,
}

impl From<hit_test::HitTestResult> for HitTestResult {
    fn from(value: hit_test::HitTestResult) -> Self {
        HitTestResult::from(&value)
    }
}

impl From<&hit_test::HitTestResult> for HitTestResult {
    fn from(value: &hit_test::HitTestResult) -> Self {
        HitTestResult {
            mark: value.mark,
            bounds: Rect::from(value.bounds),
        }
    }
}
